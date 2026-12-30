using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;

namespace Hk30Game.Entities
{
    /// <summary>玩家：行走←→/AD、跳跃Space/↑/W、下蹲↓/S、互动E（上下文由场景控制）</summary>
    public class Player
    {
        public float X, Y, VX, VY;
        public bool OnGround, FacingRight = true, Moving, Crouching;
        public float WalkTime;
        public int W = 48, H = 64;
        public int CurrentH => Crouching ? 42 : H;   // 下蹲时碰撞盒变矮，脚底对齐不变

        public Rectangle Rect => new Rectangle((int)X, (int)Y, W, CurrentH);
        public float CenterX => X + W / 2f;

        public void Reset(float x, int groundY)
        {
            Crouching = false;
            X = x; Y = groundY - CurrentH; VX = VY = 0; OnGround = true; FacingRight = true;
        }

        public void Update(float dt, InputManager input, int worldWidth, int groundY, List<Rectangle> solids, bool allowJump)
        {
            Crouching = input.Down && OnGround;       // 落地才能下蹲
            float speed = Crouching ? 115f : 230f;    // 下蹲移动减半
            VX = 0;
            if (input.Left) { VX = -speed; FacingRight = false; }
            if (input.Right) { VX = speed; FacingRight = true; }
            Moving = VX != 0;
            if (Moving) WalkTime += dt; else WalkTime = 0;

            // 上方向键/↑/W 与空格都能起跳
            if (allowJump && OnGround && (input.Pressed(Keys.Space) || input.Pressed(Keys.Up) || input.Pressed(Keys.W)))
                VY = -420f;
            VY += 1100f * dt;

            X += VX * dt;
            var r = Rect;
            foreach (var s in solids)
            {
                if (r.Intersects(s))
                {
                    if (VX > 0) X = s.Left - W;
                    else if (VX < 0) X = s.Right;
                    r = Rect;
                }
            }
            X = MathHelper.Clamp(X, 0, worldWidth - W);

            Y += VY * dt;
            OnGround = false;
            r = Rect;
            if (Y + CurrentH >= groundY) { Y = groundY - CurrentH; VY = 0; OnGround = true; r = Rect; }
            foreach (var s in solids)
            {
                if (r.Intersects(s))
                {
                    if (VY > 0) { Y = s.Top - CurrentH; VY = 0; OnGround = true; }
                    else if (VY < 0) { Y = s.Bottom; VY = 0; }
                    r = Rect;
                }
            }
        }

        public void Draw(SpriteBatch sb, AssetManager assets, int camX)
        {
            // 走路时用4帧横向sheet，站立时用单张idle；sprite脚底对齐碰撞盒底、水平居中
            bool walking = Moving && OnGround;
            var tex = walking ? assets.Get("player_walk") : null;
            Rectangle? src = null;
            int sw, sh;
            if (tex != null)
            {
                int fw = tex.Width / 4;
                int frame = (int)(WalkTime * 8) % 4;
                src = new Rectangle(frame * fw, 0, fw, tex.Height);
                sw = fw; sh = tex.Height;
            }
            else
            {
                tex = assets.Get("player");
                if (tex == null) return;
                sw = tex.Width; sh = tex.Height;
            }
            float bob = walking ? (float)Math.Sin(WalkTime * 12) * 1.5f : 0;
            float scaleY = Crouching ? 0.68f : 1f;
            // 以脚底中心为锚点绘制：下蹲纵向压缩时脚底位置保持不变
            var origin = new Vector2(sw / 2f, sh);
            var pos = new Vector2((int)(X + W / 2f - camX), (int)(Y + CurrentH + bob));
            sb.Draw(tex, pos, src, Color.White, 0f, origin, new Vector2(1f, scaleY),
                FacingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0f);
        }
    }
}