using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;

namespace Hk30Game.Mechanics
{
    public enum PhotoState { None, Aiming, Timing, Done }

    /// <summary>
    /// 第1关核心玩法：摄影记者。
    /// 机位移动 → 取景框对准旗杆（方向键微调）→ 00:00时机条 → 红心瞬间按快门 → 三维评价。
    /// 错过可重试：历史时刻会"重演"。
    /// </summary>
    public class PhotographyMechanic
    {
        private readonly Game1 _g;
        public PhotoState State = PhotoState.None;
        public SpotDef Spot;
        public float AimX = 75, AimY = -45;      // 十字线相对旗杆目标的偏移
        public bool CountdownStarted;
        public float CeremonyRemaining = 45f;    // 距零时秒数（压缩演出）
        public float Pointer;                    // 时机条指针 0..1
        public int ReplayCount;
        public string LastRating;
        public float LastTotal, LastAlign, LastTiming;

        public Action<string, float> OnShutter;
        public Action OnMiss;

        public PhotographyMechanic(Game1 g) { _g = g; }

        public float Align => 1f - MathHelper.Clamp((float)Math.Sqrt(AimX * AimX + AimY * AimY) / 150f, 0, 1);

        public void Reset()
        {
            State = PhotoState.None; Spot = null; CountdownStarted = false;
            CeremonyRemaining = 45; Pointer = 0; ReplayCount = 0;
        }

        public void EnterSpot(SpotDef spot)
        {
            Spot = spot;
            State = PhotoState.Aiming;
            AimX = 75; AimY = -45;
            if (!CountdownStarted)
            {
                CountdownStarted = true;
                CeremonyRemaining = 45;
                _g.State.SetFlag("countdown_started");
            }
        }

        public void Exit()
        {
            if (State == PhotoState.Aiming) { State = PhotoState.None; Spot = null; }
        }

        public void Update(float dt)
        {
            if (State == PhotoState.Done) return;
            var input = _g.Input;

            // 全局仪式倒计时（进入首个机位后启动）
            if (CountdownStarted && State != PhotoState.Timing)
            {
                CeremonyRemaining -= dt;
                if (CeremonyRemaining <= 0)
                {
                    CeremonyRemaining = 0;
                    if (State == PhotoState.Aiming)
                    {
                        State = PhotoState.Timing;
                        Pointer = 0;
                        _g.State.SetFlag("midnight");
                    }
                    else
                    {
                        // 不在机位 = 错过，历史重演
                        CeremonyRemaining = 20;
                        ReplayCount++;
                        OnMiss?.Invoke();
                    }
                }
            }

            if (State == PhotoState.Aiming)
            {
                float spd = 130f * dt;
                if (input.IsDown(Keys.Left) || input.IsDown(Keys.A)) AimX -= spd;
                if (input.IsDown(Keys.Right) || input.IsDown(Keys.D)) AimX += spd;
                if (input.IsDown(Keys.Up) || input.IsDown(Keys.W)) AimY -= spd;
                if (input.IsDown(Keys.Down) || input.IsDown(Keys.S)) AimY += spd;
                AimX = MathHelper.Clamp(AimX, -150, 150);
                AimY = MathHelper.Clamp(AimY, -150, 150);
                if (input.Pressed(Keys.Escape)) Exit();
            }
            else if (State == PhotoState.Timing)
            {
                Pointer += dt / 2.4f;
                if (input.AnyPressed(Keys.E, Keys.Space, Keys.Enter))
                {
                    float timing = 1f - MathHelper.Clamp(Math.Abs(Pointer - 0.5f) / 0.5f, 0, 1);
                    var rating = _g.Photos.Evaluate(Spot.Quality, Align, timing, out float total);
                    LastRating = rating; LastTotal = total; LastAlign = Align; LastTiming = timing;
                    State = PhotoState.Done;
                    _g.State.SetFlag("shutter_pressed");
                    OnShutter?.Invoke(rating, total);
                }
                else if (Pointer >= 1f)
                {
                    // 未按快门 = 错过，历史重演
                    State = PhotoState.Aiming;
                    CeremonyRemaining = 20;
                    ReplayCount++;
                    OnMiss?.Invoke();
                }
            }
        }

        public string CountdownText
        {
            get
            {
                if (!CountdownStarted) return "";
                if (State == PhotoState.Timing || State == PhotoState.Done) return "00:00 升旗！";
                int s = (int)Math.Ceiling(CeremonyRemaining);
                return $"距零时 00:{s:D2}";
            }
        }
    }
}