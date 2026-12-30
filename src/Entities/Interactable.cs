using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;

namespace Hk30Game.Entities
{
    /// <summary>互动点：碰撞/互动盒在chapters.json独立定义，与sprite尺寸解耦；FootY 为物件脚底纵深</summary>
    public class Interactable
    {
        public InteractDef Def;
        /// <summary>所在章节的地面地平线，由场景在加载时写入（用于纵深缩放与判定）</summary>
        public int GroundY;
        public Interactable(InteractDef def) { Def = def; }

        public Rectangle Rect => new Rectangle(Def.X, Def.Y, Def.W, Def.H);
        /// <summary>物件脚底 Y = 盒子底边</summary>
        public float FootY => Def.Y + Def.H;
        /// <summary>是否立在可走动纵深带内（挂墙的画/旗杆等不在带内，只看横向）</summary>
        public bool HasDepth => GroundY > 0 && Depth.InBand(FootY, GroundY);

        public void Draw(SpriteBatch sb, AssetManager assets, int camX)
        {
            if (string.IsNullOrEmpty(Def.Sprite)) return;
            var tex = assets.Get(Def.Sprite);
            if (tex == null) return;
            float scale = HasDepth ? Depth.Scale(FootY, GroundY) : 1f;
            // 以盒子底边中点为锚点缩放，保证立在地面的物件脚底不漂移
            sb.Draw(tex, new Vector2(Def.X + Def.W / 2f - camX, FootY), null, Color.White, 0f,
                new Vector2(tex.Width / 2f, tex.Height), scale, SpriteEffects.None, 0f);
        }
    }
}
