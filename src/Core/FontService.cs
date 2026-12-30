using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SD = System.Drawing;
using XnaColor = Microsoft.Xna.Framework.Color;
using XnaRect = Microsoft.Xna.Framework.Rectangle;

namespace Hk30Game.Core
{
    /// <summary>
    /// 中文渲染服务：优先MGCB构建的 Chinese.spritefont（Microsoft YaHei + CJK）；
    /// 若字体内容缺失/加载失败，兜底用 System.Drawing 运行时字图集。
    /// </summary>
    public class FontService
    {
        private SpriteFont _spriteFont;
        private GlyphAtlas _atlas;
        public bool UsingSpriteFont => _spriteFont != null;
        public const float LineHeight = 30f;

        public void Init(GraphicsDevice gd, ContentManager content)
        {
            try
            {
                _spriteFont = content.Load<SpriteFont>("Fonts/Chinese");
            }
            catch (Exception)
            {
                _spriteFont = null;
            }
            if (_spriteFont == null)
                _atlas = new GlyphAtlas(gd);
        }

        public Vector2 MeasureString(string text, float scale = 1f)
        {
            if (string.IsNullOrEmpty(text)) return Vector2.Zero;
            if (_spriteFont != null) return _spriteFont.MeasureString(text) * scale;
            return _atlas.Measure(text) * scale;
        }

        public void DrawString(SpriteBatch sb, string text, Vector2 pos, XnaColor color, float scale = 1f)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (_spriteFont != null)
            {
                sb.DrawString(_spriteFont, text, pos, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
                return;
            }
            _atlas.Draw(sb, text, pos, color, scale);
        }

        public void DrawStringCentered(SpriteBatch sb, string text, float centerX, float y, XnaColor color, float scale = 1f)
        {
            var size = MeasureString(text, scale);
            DrawString(sb, text, new Vector2(centerX - size.X / 2f, y), color, scale);
        }

        /// <summary>中文逐字换行</summary>
        public List<string> Wrap(string text, float maxWidth, float scale = 1f)
        {
            var lines = new List<string>();
            if (string.IsNullOrEmpty(text)) return lines;
            foreach (var para in text.Split('\n'))
            {
                var cur = "";
                foreach (var ch in para)
                {
                    var test = cur + ch;
                    if (MeasureString(test, scale).X > maxWidth && cur.Length > 0)
                    {
                        lines.Add(cur);
                        cur = ch.ToString();
                    }
                    else cur = test;
                }
                lines.Add(cur);
            }
            return lines;
        }

        /// <summary>运行时字图集兜底（System.Drawing + Microsoft YaHei）</summary>
        private class GlyphAtlas
        {
            private readonly Texture2D _tex;
            private readonly GraphicsDevice _gd;
            private readonly Dictionary<char, (XnaRect Rect, int W)> _glyphs = new();
            private int _cx, _cy, _rowH;
            private const int Size = 2048;
            private readonly SD.Font _font;
            private readonly SD.StringFormat _fmt;

            public GlyphAtlas(GraphicsDevice gd)
            {
                _gd = gd;
                _tex = new Texture2D(gd, Size, Size);
                _font = new SD.Font("Microsoft YaHei", 22f, SD.FontStyle.Regular, SD.GraphicsUnit.Pixel);
                _fmt = (SD.StringFormat)SD.StringFormat.GenericTypographic.Clone();
                _fmt.FormatFlags |= SD.StringFormatFlags.NoWrap | SD.StringFormatFlags.LineLimit;
            }

            private void Ensure(char c)
            {
                if (_glyphs.ContainsKey(c)) return;
                var s = c.ToString();
                SD.Size measured;
                using (var tmp = new SD.Bitmap(8, 8))
                using (var g = SD.Graphics.FromImage(tmp))
                    measured = SD.Size.Ceiling(g.MeasureString(s, _font, int.MaxValue, _fmt));
                int w = Math.Max(4, measured.Width + 2), h = Math.Max(4, measured.Height + 2);
                if (_cx + w > Size) { _cx = 0; _cy += _rowH + 2; _rowH = 0; }
                if (_cy + h > Size) { _glyphs.Clear(); _cx = _cy = _rowH = 0; }
                using (var bmp = new SD.Bitmap(w, h))
                {
                    using (var g = SD.Graphics.FromImage(bmp))
                    {
                        g.Clear(SD.Color.Transparent);
                        g.TextRenderingHint = SD.Text.TextRenderingHint.AntiAliasGridFit;
                        using var br = new SD.SolidBrush(SD.Color.White);
                        g.DrawString(s, _font, br, 1, 1, _fmt);
                    }
                    var data = new XnaColor[w * h];
                    var bytes = new byte[w * h * 4];
                    var bd = bmp.LockBits(new SD.Rectangle(0, 0, w, h), SD.Imaging.ImageLockMode.ReadOnly, SD.Imaging.PixelFormat.Format32bppArgb);
                    System.Runtime.InteropServices.Marshal.Copy(bd.Scan0, bytes, 0, bytes.Length);
                    bmp.UnlockBits(bd);
                    // BGRA → 预乘Alpha（白色字形）
                    for (int i = 0; i < data.Length; i++)
                    {
                        byte a = bytes[i * 4 + 3];
                        data[i] = new XnaColor(a, a, a, a);
                    }
                    var rect = new XnaRect(_cx, _cy, w, h);
                    _tex.SetData(0, rect, data, 0, data.Length);
                    _glyphs[c] = (rect, w - 2);
                    _cx += w + 2;
                    _rowH = Math.Max(_rowH, h);
                }
            }

            public Vector2 Measure(string text)
            {
                float x = 0, y = 0, maxX = 0;
                foreach (var c in text)
                {
                    if (c == '\n') { y += LineHeight; x = 0; continue; }
                    Ensure(c);
                    x += _glyphs[c].W;
                    maxX = Math.Max(maxX, x);
                }
                return new Vector2(maxX, y + LineHeight);
            }

            public void Draw(SpriteBatch sb, string text, Vector2 pos, XnaColor color, float scale)
            {
                float x = pos.X, y = pos.Y;
                foreach (var c in text)
                {
                    if (c == '\n') { y += LineHeight * scale; x = pos.X; continue; }
                    Ensure(c);
                    var g = _glyphs[c];
                    sb.Draw(_tex, new Vector2(x, y), g.Rect, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
                    x += g.W * scale;
                }
            }
        }
    }
}