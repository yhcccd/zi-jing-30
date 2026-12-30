using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;

namespace Hk30Game.Entities
{
    /// <summary>NPC：数据驱动位置/互动盒，sprite可替换；FootY 决定街道纵深（远小近大）</summary>
    public class Npc
    {
        public NpcDef Def;
        public float X;
        public int GroundY;
        /// <summary>脚底 Y（街道纵深），默认站在地平线</summary>
        public float FootY;
        public bool FacingLeft;
        private float _bob;

        public Npc(NpcDef def, int groundY)
        {
            Def = def; X = def.X; GroundY = groundY;
            FootY = def.FootY ?? groundY;
        }

        public float Y => FootY - Def.H;
        public Rectangle InteractRect => new Rectangle((int)X - 14, (int)Y - 10, Def.W + 28, Def.H + 20);

        public void Update(float dt) { _bob += dt; }

        public void Draw(SpriteBatch sb, AssetManager assets, FontService font, int camX, bool near)
        {
            var tex = assets.Get(Def.Sprite);
            float scale = Depth.Scale(FootY, GroundY);
            if (tex != null)
            {
                float bob = (float)Math.Sin(_bob * 2.2) * 1.5f;
                // 以脚底中心为锚点做透视缩放：脚底贴住自己的纵深位置，水平居中
                sb.Draw(tex, new Vector2(X + Def.W / 2f - camX, FootY + bob), null, Color.White, 0f,
                    new Vector2(tex.Width / 2f, tex.Height), scale,
                    FacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            }
            if (near)
                font.DrawStringCentered(sb, Def.Name, X - camX + Def.W / 2f, Y - 28, new Color(244, 196, 48), 0.85f);
        }
    }
}
