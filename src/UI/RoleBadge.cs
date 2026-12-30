using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;

namespace Hk30Game.UI
{
    /// <summary>身份徽章："你的身份：摄影记者"</summary>
    public class RoleBadge
    {
        public void Draw(SpriteBatch sb, Game1 g)
        {
            var text = g.Role.BadgeText;
            var size = g.Font.MeasureString(text, 0.95f);
            int w = (int)size.X + 56, h = 36;
            sb.Draw(g.Pixel, new Rectangle(12, 12, w, h), new Color(12, 16, 34, 220));
            sb.Draw(g.Pixel, new Rectangle(12, 12, 4, h), new Color(244, 196, 48));
            var icon = g.Assets.Get("camera_old");
            if (icon != null) sb.Draw(icon, new Vector2(22, 14), null, Color.White, 0f, Vector2.Zero, 0.9f, SpriteEffects.None, 0f);
            g.Font.DrawString(sb, text, new Vector2(56, 19), new Color(244, 196, 48), 0.95f);
        }
    }
}