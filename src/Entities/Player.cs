using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;

namespace Hk30Game.Entities
{
    /// <summary>
    /// 玩家：四向走动。
    /// ←→/AD 沿街道左右移动；↑/W 向街道远处（屏幕上方）走；↓/S 向镜头近处（屏幕下方）走。
    /// 无跳跃/下蹲：第一关是雨夜街道探索，上下用于表现纵深走位。
    /// 纵向移动带被限制在人行道/路面范围内，并按脚底 Y 做透视缩放。
    /// </summary>
    public class Player
    {
        public float X, Y, VX, VY;
        public bool FacingRight = true, Moving;
        public float WalkTime;
        public int W = 48, H = 64;

        // 纵深活动边界（脚底 Y，由场景按 GroundY 传入）
        private int _depthTop = 548, _depthBottom = 696;
        // 当前透视缩放（每帧 Update 计算，Draw 使用）
        private float _depthScale = 1f;

        public Rectangle Rect => new Rectangle((int)X, (int)Y, W, H);
        public float CenterX => X + W / 2f;
        /// <summary>脚底 Y（碰撞盒底边），也是深度排序与绘制锚点。</summary>
        public float FootY => Y + H;
        /// <summary>脚底占地盒（四向走动用脚底判定障碍，而不是整身，避免被身后物体挡住）</summary>
        private Rectangle FootRect => new Rectangle((int)X + 8, (int)(FootY - 16), W - 16, 16);

        public void Reset(float x, int groundY)
        {
            // 出生在街道纵深带的中道：向上（远处店前）与向下（近处马路）都有活动空间
            X = x; Y = groundY + Depth.TopPad + Depth.BandPx / 2 - H;
            VX = VY = 0; FacingRight = true; Moving = false;
            WalkTime = 0; _depthScale = Depth.Scale(FootY, groundY);
        }

        /// <param name="depthTop">脚底可到达的最远处（较小 Y，屏幕上方，通常=地面地平线）</param>
        /// <param name="depthBottom">脚底可到达的最近处（较大 Y，屏幕下方）</param>
        /// <param name="controlEnabled">false=拍照取景/演出锁定，方向键交给摄影机制，玩家原地站立</param>
        public void Update(float dt, InputManager input, int worldWidth, int groundY,
            int depthTop, int depthBottom, List<Rectangle> solids, bool controlEnabled)
        {
            _depthTop = depthTop;
            _depthBottom = depthBottom;

            if (!controlEnabled)
            {
                VX = 0; VY = 0; Moving = false; WalkTime = 0;
                return;
            }

            const float speed = 230f;
            VX = 0; VY = 0;
            if (input.Left) { VX = -speed; FacingRight = false; }
            if (input.Right) { VX = speed; FacingRight = true; }
            if (input.Up) VY = -speed;
            if (input.Down) VY = speed;

            Moving = VX != 0 || VY != 0;
            if (Moving) WalkTime += dt; else WalkTime = 0;

            // —— X 轴位移与碰撞解算（用脚底占地盒） ——
            X += VX * dt;
            var r = FootRect;
            foreach (var s in solids)
            {
                if (r.Intersects(s))
                {
                    if (VX > 0) X = s.Left - (W - 8);   // 脚底盒右边贴住障碍左边
                    else if (VX < 0) X = s.Right - 8;   // 脚底盒左边贴住障碍右边
                    r = FootRect;
                }
            }
            X = MathHelper.Clamp(X, 0, worldWidth - W);

            // —— Y 轴（纵深）位移与碰撞解算 ——
            Y += VY * dt;
            r = FootRect;
            foreach (var s in solids)
            {
                if (r.Intersects(s))
                {
                    if (VY > 0) Y = s.Top - H;          // 脚底贴住障碍上沿（停在前面）
                    else if (VY < 0) Y = s.Bottom + 16 - H; // 脚底盒上沿贴住障碍下沿（停在后边）
                    r = FootRect;
                }
            }

            // 纵深边界：脚底始终落在街道可走动带内
            float foot = FootY;
            if (foot < depthTop) Y = depthTop - H;
            else if (foot > depthBottom) Y = depthBottom - H;

            // 透视缩放：越远（脚底 Y 越小）越小，越近（Y 越大）越大
            _depthScale = Depth.Scale(FootY, groundY);
        }

        public void Draw(SpriteBatch sb, AssetManager assets, int camX)
        {
            // 走路时用4帧横向sheet，站立时用单张idle；sprite脚底对齐碰撞盒底、水平居中
            bool walking = Moving;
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
            // 以脚底中心为锚点做等比透视缩放：上下走到街道远处/近处时脚底位置保持贴地
            var origin = new Vector2(sw / 2f, sh);
            var pos = new Vector2((int)(X + W / 2f - camX), (int)(FootY + bob));
            sb.Draw(tex, pos, src, Color.White, 0f, origin, new Vector2(_depthScale, _depthScale),
                FacingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0f);
        }
    }
}
