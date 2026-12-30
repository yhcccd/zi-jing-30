using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;

namespace Hk30Game.Entities
{
    /// <summary>互动点：碰撞/互动盒在chapters.json独立定义，与sprite尺寸解耦</summary>
    public class Interactable
    {
        public InteractDef Def;
        public Interactable(InteractDef def) { Def = def; }

        public Rectangle Rect => new Rectangle(Def.X, Def.Y, Def.W, Def.H);

        public void Draw(SpriteBatch sb, AssetManager assets, int camX)
        {
            if (string.IsNullOrEmpty(Def.Sprite)) return;
            var tex = assets.Get(Def.Sprite);
            if (tex != null)
                sb.Draw(tex, new Vector2(Def.X - camX, Def.Y), Color.White);
        }
    }
}