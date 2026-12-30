using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;

namespace Hk30Game.Entities
{
    /// <summary>NPC：数据驱动位置/互动盒， sprite可替换</summary>
    public class Npc
    {
        public NpcDef Def;
        public float X;
        public int GroundY;
        public bool FacingLeft;
        private float _bob;

        public Npc(NpcDef def, int groundY)
        {
            Def = def; X = def.X; GroundY = groundY;
        }

        public float Y => GroundY - Def.H;
        public Rectangle InteractRect => new Rectangle((int)X - 14, (int)Y - 10, Def.W + 28, Def.H + 20);

        public void Update(float dt) { _bob += dt; }

        public void Draw(SpriteBatch sb, AssetManager assets, FontService font, int camX, bool near)
        {
            var tex = assets.Get(Def.Sprite);
            if (tex != null)
            {
                float bob = (float)Math.Sin(_bob * 2.2) * 1.5f;
                // sprite脚底对齐互动盒底、水平居中（换不同尺寸美术不改代码）
                sb.Draw(tex, new Vector2((int)(X + Def.W / 2f - tex.Width / 2f - camX), (int)(Y + Def.H - tex.Height + bob)), null, Color.White, 0f, Vector2.Zero, 1f,
                    FacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            }
            if (near)
                font.DrawStringCentered(sb, Def.Name, X - camX + Def.W / 2f, Y - 28, new Color(244, 196, 48), 0.85f);
        }
    }
}