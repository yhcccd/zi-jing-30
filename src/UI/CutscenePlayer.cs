using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;

namespace Hk30Game.UI
{
    /// <summary>小剧场：照片定格 + 史实字幕（可跳过）</summary>
    public class CutscenePlayer
    {
        public bool Active { get; private set; }
        private Texture2D _photo;
        private string _caption;
        private List<string> _lines;
        private Action _onDone;
        private int _lineIdx;
        private float _lineT;

        public void Start(Texture2D photo, string caption, List<string> lines, Action onDone)
        {
            _photo = photo; _caption = caption; _lines = lines ?? new List<string>();
            _onDone = onDone; _lineIdx = 0; _lineT = 0; Active = true;
        }

        public void Update(Game1 g, float dt)
        {
            if (!Active) return;
            _lineT += dt;
            if (_lineT > 3.4f) { _lineT = 0; _lineIdx++; }
            if (g.Input.AnyPressed(Keys.E, Keys.Enter, Keys.Escape) || _lineIdx > _lines.Count)
            {
                Active = false;
                _onDone?.Invoke();
            }
        }

        public void Draw(SpriteBatch sb, Game1 g)
        {
            if (!Active) return;
            sb.Draw(g.Pixel, new Rectangle(0, 0, Game1.ScreenW, Game1.ScreenH), new Color(4, 5, 12));

            // 照片定格（白边）
            int pw = 880, ph = 495, px = (Game1.ScreenW - pw) / 2, py = 46;
            sb.Draw(g.Pixel, new Rectangle(px - 6, py - 6, pw + 12, ph + 12), Color.White);
            if (_photo != null) sb.Draw(_photo, new Rectangle(px, py, pw, ph), Color.White);

            g.Font.DrawStringCentered(sb, _caption ?? "", Game1.ScreenW / 2f, py + ph + 22, new Color(244, 196, 48), 1.25f);

            if (_lineIdx < _lines.Count)
            {
                var lines = g.Font.Wrap(_lines[_lineIdx], 1100);
                float ly = py + ph + 66;
                foreach (var l in lines)
                {
                    g.Font.DrawStringCentered(sb, l, Game1.ScreenW / 2f, ly, Color.White, 1f);
                    ly += FontService.LineHeight;
                }
            }
            g.Font.DrawString(sb, "E / Enter 跳过", new Vector2(Game1.ScreenW - 170, Game1.ScreenH - 34), new Color(140, 145, 160), 0.9f);
        }
    }
}