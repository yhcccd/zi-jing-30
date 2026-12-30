using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;

namespace Hk30Game.UI
{
    /// <summary>对话框：打字机文本 + 选项 + 说话人</summary>
    public class DialogueBox
    {
        public void Draw(SpriteBatch sb, Game1 g)
        {
            var d = g.Dialogue;
            if (!d.Active || d.Node == null) return;
            var font = g.Font;
            var pixel = g.Pixel;

            int x = 20, y = Game1.ScreenH - 200, w = Game1.ScreenW - 40, h = 184;
            sb.Draw(pixel, new Rectangle(x, y, w, h), new Color(12, 16, 34, 235));
            sb.Draw(pixel, new Rectangle(x, y, w, 3), new Color(244, 196, 48));
            sb.Draw(pixel, new Rectangle(x, y + h - 3, w, 3), new Color(244, 196, 48, 120));

            // 说话人标签
            if (!string.IsNullOrEmpty(d.Node.Speaker))
            {
                var nameSize = font.MeasureString(d.Node.Speaker, 1f);
                sb.Draw(pixel, new Rectangle(x + 16, y - 26, (int)nameSize.X + 28, 30), new Color(244, 196, 48));
                font.DrawString(sb, d.Node.Speaker, new Vector2(x + 30, y - 24), new Color(20, 20, 30), 1f);
            }

            // 正文（打字机）
            var lines = font.Wrap(d.VisibleText, w - 48);
            float ty = y + 18;
            foreach (var line in lines)
            {
                font.DrawString(sb, line, new Vector2(x + 24, ty), Color.White);
                ty += FontService.LineHeight;
            }

            // 选项
            if (d.TypingDone && d.Node.Options != null && d.Node.Options.Count > 0)
            {
                float oy = y + h - 24 - d.Node.Options.Count * 28;
                for (int i = 0; i < d.Node.Options.Count; i++)
                {
                    bool sel = i == d.SelectedOption;
                    var c = sel ? new Color(244, 196, 48) : new Color(190, 195, 210);
                    font.DrawString(sb, (sel ? "＞ " : "   ") + d.Node.Options[i].Text, new Vector2(x + 32, oy), c);
                    oy += 28;
                }
                font.DrawString(sb, "↑↓ 选择 · E 确认", new Vector2(x + w - 200, y + 12), new Color(140, 145, 160), 0.85f);
            }
            else if (d.TypingDone)
            {
                font.DrawString(sb, "E ▼", new Vector2(x + w - 70, y + h - 34), new Color(244, 196, 48));
            }
        }
    }
}