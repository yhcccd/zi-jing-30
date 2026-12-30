using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;

namespace Hk30Game.Mechanics
{
    public enum PhotoState { None, Aiming, Timing, Done }

    /// <summary>
    /// 第1关核心玩法：摄影记者。
    /// 机位移动 → 取景框对准旗杆（方向键微调，雨夜手会抖）→ 00:00时机条 → 红心瞬间按快门 → 三维评价。
    /// 难度：倒计时 30 秒、微调速度慢、准星随风摆动、时机条更快、重演会扣机位位置分。
    /// 错过可重试：历史时刻会"重演"。
    /// </summary>
    public class PhotographyMechanic
    {
        private readonly Game1 _g;
        public PhotoState State = PhotoState.None;
        public SpotDef Spot;
        public float AimX = 75, AimY = -45;      // 十字线相对旗杆目标的偏移
        public bool CountdownStarted;
        public float CeremonyRemaining = 30f;    // 距零时秒数（压缩演出）
        public float Pointer;                    // 时机条指针 0..1
        public int ReplayCount;
        public string LastRating;
        public float LastTotal, LastAlign, LastTiming, LastQuality;

        // 雨夜手抖：随风漂移量，玩家要实时抵消
        public float DriftX, DriftY;
        private float _aimTime;
        public float EffectiveAimX => AimX + DriftX;
        public float EffectiveAimY => AimY + DriftY;

        public Action<string, float> OnShutter;
        public Action OnMiss;

        private const float AimSpeed = 85f;          // 微调速度（原 130，调慢更难对准）
        private const float AlignRadius = 120f;      // 对准有效半径（原 150，更严）
        private const float TimingSweep = 1.7f;      // 时机条扫完全程秒数（原 2.4，更快）
        private const float CountdownStart = 30f;    // 进入首个机位后到零时的秒数（原 45）
        private const float ReplayReset = 12f;       // 错过重演的倒计时（原 20）

        public PhotographyMechanic(Game1 g) { _g = g; }

        public float Align => 1f - MathHelper.Clamp(
            (float)Math.Sqrt(EffectiveAimX * EffectiveAimX + EffectiveAimY * EffectiveAimY) / AlignRadius, 0, 1);

        public void Reset()
        {
            State = PhotoState.None; Spot = null; CountdownStarted = false;
            CeremonyRemaining = CountdownStart; Pointer = 0; ReplayCount = 0;
            DriftX = DriftY = 0; _aimTime = 0; LastQuality = 0;
        }

        public void EnterSpot(SpotDef spot)
        {
            Spot = spot;
            State = PhotoState.Aiming;
            AimX = 75; AimY = -45;
            _aimTime = 0; DriftX = DriftY = 0;
            if (!CountdownStarted)
            {
                CountdownStarted = true;
                CeremonyRemaining = CountdownStart;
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
                        CeremonyRemaining = ReplayReset;
                        ReplayCount++;
                        OnMiss?.Invoke();
                    }
                }
            }

            if (State == PhotoState.Aiming)
            {
                float spd = AimSpeed * dt;
                if (input.IsDown(Keys.Left) || input.IsDown(Keys.A)) AimX -= spd;
                if (input.IsDown(Keys.Right) || input.IsDown(Keys.D)) AimX += spd;
                if (input.IsDown(Keys.Up) || input.IsDown(Keys.W)) AimY -= spd;
                if (input.IsDown(Keys.Down) || input.IsDown(Keys.S)) AimY += spd;
                AimX = MathHelper.Clamp(AimX, -120, 120);
                AimY = MathHelper.Clamp(AimY, -120, 120);
                // 雨夜手抖：准星两轴合成摆动（约 ±10px / ±8px）
                _aimTime += dt;
                DriftX = (float)(Math.Sin(_aimTime * 2.3) * 7.0 + Math.Sin(_aimTime * 4.7) * 3.0);
                DriftY = (float)(Math.Sin(_aimTime * 3.1 + 1.3) * 6.0 + Math.Sin(_aimTime * 5.3) * 2.0);
                if (input.Pressed(Keys.Escape)) Exit();
            }
            else if (State == PhotoState.Timing)
            {
                Pointer += dt / TimingSweep;
                if (input.AnyPressed(Keys.E, Keys.Space, Keys.Enter))
                {
                    float timing = 1f - MathHelper.Clamp(Math.Abs(Pointer - 0.5f) / 0.5f, 0, 1);
                    // 重演惩罚：每重演一次，机位位置分打 13 折（最低保留 60%）
                    float qEff = Spot.Quality * Math.Max(0.6f, 1f - 0.13f * ReplayCount);
                    LastQuality = qEff;
                    var rating = _g.Photos.Evaluate(qEff, Align, timing, out float total);
                    LastRating = rating; LastTotal = total; LastAlign = Align; LastTiming = timing;
                    State = PhotoState.Done;
                    _g.State.SetFlag("shutter_pressed");
                    OnShutter?.Invoke(rating, total);
                }
                else if (Pointer >= 1f)
                {
                    // 未按快门 = 错过，历史重演
                    State = PhotoState.Aiming;
                    CeremonyRemaining = ReplayReset;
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
