using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;

namespace Hk30Game.Entities
{
    /// <summary>可拾取物（老相机等）</summary>
    public class Collectible
    {
        public CollectDef Def;
        public bool Taken;
        private float _t;

        public Collectible(CollectDef def) { Def = def; }
        public Rectangle Rect => new Rectangle(Def.X - 8, Def.Y - 8, 48, 48);

        public void Update(float dt) { _t += dt; }

        public void Draw(SpriteBatch sb, AssetManager assets, int camX)
        {
            if (Taken) return;
            var tex = assets.Get(Def.Sprite);
            if (tex == null) return;
            float bob = (float)Math.Sin(_t * 3) * 4;
            // 光晕
            sb.Draw(assets.Get("spot_marker"), new Vector2(Def.X - camX - 8, Def.Y + 34), Color.White * 0.6f);
            sb.Draw(tex, new Vector2(Def.X - camX, Def.Y + bob), Color.White);
        }
    }
}