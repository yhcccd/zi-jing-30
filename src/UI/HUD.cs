using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;

namespace Hk30Game.UI
{
    /// <summary>HUD：身份徽章/章节名/倒计时/按键提示/互动提示</summary>
    public class HUD
    {
        private readonly RoleBadge _badge = new();

        public void Draw(SpriteBatch sb, Game1 g, string chapterName, string countdown, string prompt)
        {
            _badge.Draw(sb, g);

            if (!string.IsNullOrEmpty(chapterName))
            {
                var size = g.Font.MeasureString(chapterName, 0.95f);
                float x = Game1.ScreenW - size.X - 20;
                sb.Draw(g.Pixel, new Rectangle((int)x - 12, 12, (int)size.X + 24, 34), new Color(12, 16, 34, 220));
                g.Font.DrawString(sb, chapterName, new Vector2(x, 18), new Color(220, 225, 240), 0.95f);
            }

            if (!string.IsNullOrEmpty(countdown))
            {
                g.Font.DrawStringCentered(sb, countdown, Game1.ScreenW / 2f, 16, new Color(255, 90, 70), 1.3f);
            }

            // 互动提示（玩家头顶）
            if (!string.IsNullOrEmpty(prompt))
            {
                g.Font.DrawStringCentered(sb, prompt, Game1.ScreenW / 2f, Game1.ScreenH - 232, new Color(244, 196, 48), 1f);
            }

            // 底部按键帮助
            var help = "←→/AD 移动 · Space 跳 · E 互动 · I 道具/相册 · H 提示 · ESC 暂停";
            g.Font.DrawString(sb, help, new Vector2(16, Game1.ScreenH - 26), new Color(120, 125, 145), 0.8f);
        }
    }
}