using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;
using Hk30Game.Mechanics;

namespace Hk30Game.UI
{
    /// <summary>取景框覆盖层：暗角/十字线/对准度/倒计时/时机条</summary>
    public class ViewfinderOverlay
    {
        private float _blink;

        public void Draw(SpriteBatch sb, Game1 g, PhotographyMechanic m, float time)
        {
            if (m.State == PhotoState.None) return;
            _blink += 0.05f;
            var font = g.Font;
            var pixel = g.Pixel;

            // 暗角（取景框外）
            var frame = new Rectangle(240, 90, 800, 470);
            var dark = new Color(5, 6, 14, 200);
            sb.Draw(pixel, new Rectangle(0, 0, Game1.ScreenW, frame.Top), dark);
            sb.Draw(pixel, new Rectangle(0, frame.Bottom, Game1.ScreenW, Game1.ScreenH - frame.Bottom), dark);
            sb.Draw(pixel, new Rectangle(0, frame.Top, frame.Left, frame.Height), dark);
            sb.Draw(pixel, new Rectangle(frame.Right, frame.Top, Game1.ScreenW - frame.Right, frame.Height), dark);

            // 取景框四角
            var gold = new Color(244, 196, 48);
            int L = 34, T = 4;
            sb.Draw(pixel, new Rectangle(frame.Left, frame.Top, L, T), gold);
            sb.Draw(pixel, new Rectangle(frame.Left, frame.Top, T, L), gold);
            sb.Draw(pixel, new Rectangle(frame.Right - L, frame.Top, L, T), gold);
            sb.Draw(pixel, new Rectangle(frame.Right - T, frame.Top, T, L), gold);
            sb.Draw(pixel, new Rectangle(frame.Left, frame.Bottom - T, L, T), gold);
            sb.Draw(pixel, new Rectangle(frame.Left, frame.Bottom - L, T, L), gold);
            sb.Draw(pixel, new Rectangle(frame.Right - L, frame.Bottom - T, L, T), gold);
            sb.Draw(pixel, new Rectangle(frame.Right - T, frame.Bottom - L, T, L), gold);

            // 目标：旗杆（取景框中心）
            float cx = frame.Center.X, cy = frame.Center.Y;
            var pole = g.Assets.Get("flag_pole");
            if (pole != null)
                sb.Draw(pole, new Vector2(cx - 8, cy - 150), null, Color.White * 0.9f, 0f, Vector2.Zero, 0.95f, SpriteEffects.None, 0f);
            var flagCn = g.Assets.Get("flag_cn");
            if (flagCn != null)
                sb.Draw(flagCn, new Vector2(cx + 8, cy - 140), null, Color.White * 0.9f, 0f, Vector2.Zero, 0.9f, SpriteEffects.None, 0f);
            font.DrawStringCentered(sb, "目标：旗杆", cx, cy + 150, new Color(200, 205, 220), 0.85f);

            // 十字线（玩家微调 + 雨夜手抖漂移）
            float ax = cx + m.EffectiveAimX, ay = cy + m.EffectiveAimY;
            var cross = m.Align > 0.85f ? new Color(120, 255, 140) : new Color(255, 120, 90);
            sb.Draw(pixel, new Rectangle((int)ax - 24, (int)ay - 1, 48, 3), cross);
            sb.Draw(pixel, new Rectangle((int)ax - 1, (int)ay - 24, 3, 48), cross);
            sb.Draw(pixel, new Rectangle((int)ax - 6, (int)ay - 6, 12, 12), cross * 0.5f);

            // 信息
            string spotInfo = $"机位：{m.Spot?.Name}   对准：{(int)(m.Align * 100)}%";
            font.DrawString(sb, spotInfo, new Vector2(frame.Left + 14, frame.Top + 12), Color.White, 0.95f);
            if ((int)(_blink * 2) % 2 == 0)
                font.DrawString(sb, "● REC", new Vector2(frame.Right - 90, frame.Top + 12), new Color(255, 80, 70), 0.95f);

            // 倒计时
            font.DrawStringCentered(sb, m.CountdownText, Game1.ScreenW / 2f, 30, new Color(255, 90, 70), 1.5f);

            if (m.State == PhotoState.Aiming)
            {
                font.DrawStringCentered(sb, "方向键微调对准旗杆 · 零时出现时机条 · ESC 退出机位",
                    Game1.ScreenW / 2f, frame.Bottom + 16, new Color(200, 205, 220), 0.95f);
            }
            else if (m.State == PhotoState.Timing)
            {
                // 时机条
                int bx = 340, by = 598, bw = 600, bh = 26;
                sb.Draw(pixel, new Rectangle(bx - 4, by - 4, bw + 8, bh + 8), new Color(20, 24, 44));
                sb.Draw(pixel, new Rectangle(bx, by, bw, bh), new Color(60, 66, 92));
                // 红心区（中心）
                sb.Draw(pixel, new Rectangle(bx + bw / 2 - 60, by, 120, bh), new Color(180, 50, 45));
                sb.Draw(pixel, new Rectangle(bx + bw / 2 - 22, by, 44, bh), new Color(255, 70, 55));
                // 指针
                int px = bx + (int)(m.Pointer * bw);
                sb.Draw(pixel, new Rectangle(px - 3, by - 10, 6, bh + 20), Color.White);
                font.DrawStringCentered(sb, "就是现在！指针到红心瞬间按 E / Space 快门！",
                    Game1.ScreenW / 2f, by - 44, new Color(244, 196, 48), 1.15f);
            }
        }
    }
}