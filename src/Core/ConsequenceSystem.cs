using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Hk30Game.Core
{
    /// <summary>
    /// 后果系统：世界状态即时反馈。
    /// 快门按下 → 人群欢呼 → 雨停 → 升旗 → 漂浮文字。
    /// </summary>
    public class ConsequenceSystem
    {
        public float RainIntensity = 1f;      // 1=大雨 0=雨停
        public bool RainStopping;
        public float CheerTimer;              // 人群欢呼剩余时间
        public float FlagProgress;            // 升旗进度 0→1
        public bool FlagsRaising;
        public bool Midnight;

        public class FloatText
        {
            public string Text; public float X, Y, Life; public Color Color;
        }
        public readonly List<FloatText> Floats = new();

        public void Reset()
        {
            RainIntensity = 1; RainStopping = false; CheerTimer = 0;
            FlagProgress = 0; FlagsRaising = false; Midnight = false;
            Floats.Clear();
        }

        /// <summary>快门成功的即时后果</summary>
        public void TriggerShutter()
        {
            CheerTimer = 5f;
            RainStopping = true;
            FlagsRaising = true;
            Midnight = true;
            AddFloat("欢呼！香港回归喇！", 1900, 420, new Color(244, 196, 48));
            AddFloat("雨停了……", 1500, 380, new Color(160, 220, 255));
        }

        public void AddFloat(string text, float x, float y, Color c)
        {
            Floats.Add(new FloatText { Text = text, X = x, Y = y, Life = 3.5f, Color = c });
        }

        public void Update(float dt)
        {
            if (RainStopping && RainIntensity > 0)
                RainIntensity = MathHelper.Max(0, RainIntensity - dt / 2.5f);
            if (CheerTimer > 0) CheerTimer -= dt;
            if (FlagsRaising && FlagProgress < 1)
                FlagProgress = MathHelper.Min(1, FlagProgress + dt / 3f);
            for (int i = Floats.Count - 1; i >= 0; i--)
            {
                Floats[i].Life -= dt;
                Floats[i].Y -= dt * 22;
                if (Floats[i].Life <= 0) Floats.RemoveAt(i);
            }
        }

        public void DrawFloats(SpriteBatch sb, FontService font, int camX)
        {
            foreach (var f in Floats)
            {
                var a = MathHelper.Clamp(f.Life / 1f, 0, 1);
                var c = f.Color * a;
                font.DrawStringCentered(sb, f.Text, f.X - camX, f.Y, c, 1.2f);
            }
        }
    }
}