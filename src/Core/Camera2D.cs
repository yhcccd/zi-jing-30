using System;
using Microsoft.Xna.Framework;

namespace Hk30Game.Core
{
    /// <summary>横向跟随相机：边界钳制 + 3层视差偏移（整数像素）</summary>
    public class Camera2D
    {
        public float X;
        public int WorldWidth = Game1.ScreenW;
        public int ViewW = Game1.ScreenW;

        public int IX => (int)Math.Round(X);

        public void Reset(float x = 0) { X = MathHelper.Clamp(x, 0, Math.Max(0, WorldWidth - ViewW)); }

        public void Follow(float targetX, float dt)
        {
            float target = MathHelper.Clamp(targetX - ViewW / 2f, 0, Math.Max(0, WorldWidth - ViewW));
            X = MathHelper.Lerp(X, target, Math.Min(1f, dt * 6f));
            if (Math.Abs(X - target) < 0.5f) X = target;
        }

        /// <summary>视差层偏移（factor: 0.2远景 / 0.5中景 / 1.0近景）</summary>
        public int Parallax(float factor) => (int)Math.Round(X * factor);
    }
}