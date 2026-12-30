using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;
using Hk30Game.Entities;
using Hk30Game.Mechanics;
using Hk30Game.UI;

namespace Hk30Game.Scenes
{
    /// <summary>
    /// 第1关「1997回归之夜」：雨夜湾仔 → 会展中心广场 → 仪式大厅。
    /// 核心玩法=摄影记者亲历升旗瞬间。
    /// </summary>
    public class Chapter1997Scene : ExplorationScene
    {
        private readonly PhotographyMechanic _mech;
        private readonly ViewfinderOverlay _viewfinder = new();
        private readonly CutscenePlayer _cutscene = new();
        private readonly Random _rnd = new(1997);
        private struct Drop { public float X, Y, Speed; }
        private Drop[] _rain;
        private bool _pendingCutscene;
        private PhotoRecord _lastPhoto;
        // 记者区闸口：需出示记者证才放行
        private InteractDef _gateDef;
        private Rectangle _gateRect;
        private bool _gateLocked;

        public Chapter1997Scene(Game1 g) : base(g)
        {
            _mech = new PhotographyMechanic(g);
            _mech.OnShutter = HandleShutter;
            _mech.OnMiss = HandleMiss;
        }

        protected override string HintContext => "chapter1";
        protected override bool BlockEsc => _mech.State != PhotoState.None && _mech.State != PhotoState.Done;
        protected override bool PlayerLocked => _mech.State != PhotoState.None;
        protected override string CountdownText => _mech.CountdownText;

        public override void OnEnter()
        {
            LoadChapter("chapter1", 80);
            G.Consequence.Reset();
            _mech.Reset();
            _pendingCutscene = false;
            G.Dialogue.OnAction = HandleAction;
            G.Dialogue.OnClosed = () =>
            {
                if (_pendingCutscene) { _pendingCutscene = false; StartCutscene(); }
            };
            G.Photos.RestoreThumbnails();
            // 存档恢复：小女孩已在玩家帮她选的机位
            if (G.State.HasFlag("girl_helped") && !string.IsNullOrEmpty(G.State.GirlSpot))
                MoveGirlToSpot(G.State.GirlSpot);
            // 记者区闸口：已放行则移除占道与互动点
            _gateDef = Def.Interactables.Find(i => i.Type == "gate");
            _gateLocked = false;
            if (_gateDef != null)
            {
                _gateRect = new Rectangle(_gateDef.X, _gateDef.Y, _gateDef.W, _gateDef.H);
                if (G.State.HasFlag("gate_unlocked")) RemoveGate();
                else _gateLocked = true;
            }
            // 雨
            _rain = new Drop[170];
            for (int i = 0; i < _rain.Length; i++)
                _rain[i] = new Drop { X = _rnd.Next(0, 1300), Y = _rnd.Next(0, 720), Speed = 520 + _rnd.Next(0, 320) };
            // 重玩已完成关卡：保留照片，世界重置
            if (G.State.HasFlag("photo_taken"))
                G.Consequence.AddFloat("重温历史时刻……", 640, 300, new Color(200, 205, 220));
        }

        public override void OnExit()
        {
            G.Dialogue.OnAction = null;
            G.Dialogue.OnClosed = null;
        }

        public override void Update(GameTime gt)
        {
            float dt = (float)gt.ElapsedGameTime.TotalSeconds;
            if (_cutscene.Active) { _cutscene.Update(G, dt); return; }
            base.Update(gt);
            // F3 调试：倒计时快进（隐藏）
            if (G.Input.Pressed(Keys.F3) && !G.State.HasFlag("photo_taken"))
            {
                _mech.CountdownStarted = true;
                _mech.CeremonyRemaining = 2f;
                G.State.SetFlag("countdown_started");
            }
            if (!Pause.Open && !InvPanel.Open) _mech.Update(dt);
            G.Consequence.Update(dt);
            UpdateRain(dt);
        }

        // ---------- 互动 ----------
        protected override void HandleInteract(Target t)
        {
            if (t.Npc != null)
            {
                var id = t.Npc.Def.Id;
                if (id == "girl")
                    G.Dialogue.Start(G.State.HasFlag("girl_helped") ? "girl_talk_helped" : "girl_meet");
                else if (id == "grandfather")
                    G.Dialogue.Start(G.Inventory.Has("press_pass") ? "grandfather_talk" : "grandfather_intro");
                else
                    G.Dialogue.Start(t.Npc.Def.Dialogue);
                return;
            }
            if (t.Inter != null)
            {
                var def = t.Inter.Def;
                if (def.Type == "gate")
                {
                    if (G.Inventory.Has("press_pass"))
                    {
                        RemoveGate();
                        G.State.SetFlag("gate_unlocked");
                        G.Save.Save(G.State);
                        G.Consequence.AddFloat("记者证已验，记者区放行！", Player.CenterX, Player.Y - 50, new Color(120, 255, 140));
                    }
                    else G.Dialogue.Start("gate_nopass");
                    return;
                }
                if (def.Type == "spot")
                {
                    var spot = Def.Spots.Find(s => s.Id == def.Id);
                    if (spot != null && _mech.State == PhotoState.None)
                    {
                        _mech.EnterSpot(spot);
                        G.Consequence.AddFloat("进入机位：" + spot.Name, Player.CenterX, Player.Y - 50, new Color(244, 196, 48));
                    }
                    return;
                }
                if (!string.IsNullOrEmpty(def.Dialogue)) G.Dialogue.Start(def.Dialogue);
            }
        }

        private void HandleAction(string action)
        {
            switch (action)
            {
                case "give_press_pass":
                    G.Inventory.Add("press_pass");
                    G.Consequence.AddFloat("获得 记者证", Player.CenterX, Player.Y - 40, new Color(120, 255, 140));
                    break;
                case "give_newspaper":
                    G.Inventory.Add("newspaper");
                    G.Consequence.AddFloat("获得 号外报纸", Player.CenterX, Player.Y - 40, new Color(120, 255, 140));
                    break;
                case "help_girl_spot1": HelpGirl("spot1"); break;
                case "help_girl_spot2": HelpGirl("spot2"); break;
                case "help_girl_spot3": HelpGirl("spot3"); break;
                case "open_album":
                    InvPanel.Open = true; InvPanel.Tab = 1;
                    break;
            }
        }

        private void RemoveGate()
        {
            _gateLocked = false;
            Solids.Remove(_gateRect);
            Interacts.RemoveAll(i => i.Def.Type == "gate");
        }

        private void HelpGirl(string spotId)
        {
            G.State.GirlSpot = spotId;
            MoveGirlToSpot(spotId);
            G.Consequence.AddFloat("小女孩跟紧了你，眼里有了光。", Player.CenterX, Player.Y - 60, new Color(232, 138, 176));
        }

        private void MoveGirlToSpot(string spotId)
        {
            var spot = Def.Spots.Find(s => s.Id == spotId);
            var girl = Npcs.Find(n => n.Def.Id == "girl");
            if (spot != null && girl != null)
            {
                // 小女孩挪到机位旁，并同步到该机位的街道纵深（脚底 Y）
                girl.X = spot.X + 64;
                girl.FootY = (spot.FootY ?? Def.GroundY) + 4;
            }
        }

        // ---------- 摄影后果 ----------
        private void HandleShutter(string rating, float total)
        {
            // 即时后果：人群欢呼 + 雨停 + 升旗
            G.Consequence.TriggerShutter();
            // 照片定格生成 = 碎片1
            var rec = G.Photos.Capture(rating, _mech.Spot?.Id, sb =>
            {
                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null, null, null);
                DrawWorld(sb);
                sb.End();
            });
            _lastPhoto = rec;
            var c = rating == "完美" ? new Color(244, 196, 48) : Color.White;
            G.Consequence.AddFloat($"{rating}照片！综合评分 {total * 100:0}", Player.CenterX, Player.Y - 60, c);
            string replayNote = _mech.ReplayCount > 0 ? $"（重演×{_mech.ReplayCount} 扣分）" : "";
            G.Consequence.AddFloat($"位置 {_mech.LastQuality * 100:0} · 对准 {_mech.LastAlign * 100:0} · 时机 {_mech.LastTiming * 100:0}{replayNote}",
                Player.CenterX, Player.Y - 96, new Color(200, 205, 220));
            G.Save.Save(G.State);
            // 情感锚点闭环：她看到了升旗 → 专属对白
            if (G.Anchors.ShouldPlayGirlAfter(G.State))
            {
                _pendingCutscene = true;
                G.Dialogue.Start("girl_after");
            }
            else StartCutscene();
        }

        private void HandleMiss()
        {
            G.Consequence.AddFloat("错过了……但历史时刻会重演！", Player.CenterX, Player.Y - 60, new Color(255, 150, 80));
            G.Consequence.AddFloat($"只剩 {12} 秒，重演×{_mech.ReplayCount} 机位分打折！", Player.CenterX, Player.Y - 96, new Color(200, 205, 220));
        }

        private void StartCutscene()
        {
            Texture2D tex = null;
            if (_lastPhoto != null) G.Photos.Thumbnails.TryGetValue(_lastPhoto.Id, out tex);
            var cs = G.Data.Facts.Cutscene1;
            _cutscene.Start(tex, cs?.Caption ?? "这一刻，游子归家。", cs?.Lines, OnCutsceneDone);
        }

        private void OnCutsceneDone()
        {
            G.State.Chapter1Completed = true;
            G.State.PrologueDone = true;
            G.Save.Save(G.State);
            G.Scenes.Switch(new TitleScene(G));
        }

        protected override void DebugSkip()
        {
            G.State.Chapter1Completed = true;
            G.State.PrologueDone = true;
            G.Save.Save(G.State);
            G.Scenes.Switch(new TitleScene(G));
        }

        // ---------- 渲染 ----------
        private void Rect(SpriteBatch sb, float x, float y, float w, float h, Color c)
            => sb.Draw(G.Pixel, new Rectangle((int)x, (int)y, (int)w, (int)h), c);

        protected override void DrawBackground(SpriteBatch sb, int camX)
        {
            // 夜空（雨夜深蓝）
            for (int i = 0; i < 6; i++)
            {
                var c = Color.Lerp(new Color(8, 10, 32), new Color(26, 32, 58), i / 5f);
                Rect(sb, 0, i * 100, Game1.ScreenW, 100, c);
            }
            // 月
            Rect(sb, 1060 - camX * 0.05f, 70, 44, 44, new Color(200, 205, 230, 60));
            Rect(sb, 1068 - camX * 0.05f, 78, 28, 28, new Color(220, 225, 245, 90));
            // 云（Kenney CC0 云砖横铺成两层云带，暗色乘调+缓慢漂移）
            var cloud = G.Assets.Get("kenney_cloud");
            if (cloud != null)
            {
                float drift = Time * 6;
                int off1 = (int)(((camX * 0.1f + drift) % 54 + 54) % 54);
                for (int cx = -off1 - 54; cx < Game1.ScreenW; cx += 54)
                    sb.Draw(cloud, new Vector2(cx, 84), new Color(46, 54, 88));
                int off2 = (int)(((camX * 0.15f - drift * 0.6f) % 54 + 54) % 54);
                for (int cx = -off2 - 54; cx < Game1.ScreenW; cx += 54)
                    sb.Draw(cloud, new Vector2(cx, 150), new Color(34, 40, 68));
            }

            int cam02 = G.Camera.Parallax(0.2f);
            int cam05 = G.Camera.Parallax(0.5f);

            // 远景：港岛天际线
            for (int i = 0; i < 32; i++)
            {
                int bx = i * 130 - cam02;
                if (bx < -140 || bx > Game1.ScreenW) continue;
                int h = 120 + (i * 53) % 170;
                Rect(sb, bx, 600 - h, 100, h, new Color(16, 20, 44));
                for (int wy = 600 - h + 14; wy < 586; wy += 22)
                    for (int wx = bx + 10; wx < bx + 88; wx += 18)
                        if ((i + wx + wy) % 4 == 0) Rect(sb, wx, wy, 6, 8, new Color(244, 196, 48, 70));
            }

            // 维港水面（Kenney CC0 水砖，暗色乘调融入雨夜）
            var water = G.Assets.Get("kenney_water");
            if (water != null)
            {
                var wc = new Color(30, 40, 72);
                for (int wx = -(cam05 % 54) - 54; wx < Game1.ScreenW; wx += 54)
                    sb.Draw(water, new Vector2(wx, 546), wc);
            }

            // 中景：九龙楼群 + 维港
            for (int i = 0; i < 24; i++)
            {
                int bx = i * 200 - cam05;
                if (bx < -220 || bx > Game1.ScreenW) continue;
                int h = 90 + (i * 71) % 130;
                Rect(sb, bx, 600 - h, 150, h, new Color(22, 26, 52));
                Rect(sb, bx, 600 - h, 150, 4, new Color(40, 46, 80));
            }

            // 近景：湾仔街道店铺（左段 x 0~1300）
            // 优先用 ansimuz《Cyberpunk Street Environment》前景层贴图（CC-BY 3.0，署名见 README/创作思路），
            // 按 ×3 最近邻放大、底边对齐 600 地平线、沿街平铺；贴图缺失时回退到程序化店铺。
            var street = G.Assets.Get("street_shops");
            if (street != null)
            {
                const int rs = 3;
                int tw = street.Width * rs, th = street.Height * rs;
                int top = 600 - th;   // 底边贴地平线，顶部略出屏
                // 0~3800（湾仔街道 + 广场 + 记者区外景）统一用街景贴图，仪式大厅（3800 起）由室内墙覆盖
                for (int wx = 0; wx < 3820; wx += tw)
                {
                    int bx = wx - camX;
                    if (bx < -tw || bx > Game1.ScreenW) continue;
                    sb.Draw(street, new Rectangle(bx, top, tw, th), Color.White);
                }
            }
            else
            {
                string[] shops = { "茶餐厅", "药房", "面家", "书店", "凉茶铺", "照相馆", "杂货", "冰室" };
                Color[] neons = { new Color(232, 138, 176), new Color(108, 212, 212), new Color(244, 196, 48), new Color(120, 255, 140) };
                for (int i = 0; i < 8; i++)
                {
                    int bx = i * 170 - camX;
                    if (bx < -200 || bx > Game1.ScreenW) continue;
                    int h = 230 + (i * 37) % 60;
                    Rect(sb, bx, 600 - h, 156, h, new Color(28, 34, 56));
                    Rect(sb, bx + 18, 600 - h + 26, 120, 28, neons[i % 4] * 0.85f);
                    G.Font.DrawString(sb, shops[i], new Vector2(bx + 30, 600 - h + 30), new Color(16, 18, 30), 0.85f);
                    for (int wy = 600 - h + 80; wy < 560; wy += 46)
                        Rect(sb, bx + 24, wy, 108, 26, new Color(244, 196, 48, 40));
                }
            }

            // 原来这里是一段程序化的「会展中心剪影」；换成街景贴图后，剪影会变成一块纯色大板，
            // 与像素街景不统一，故不再绘制（贴图缺失时仍可见下方程序化店铺兜底）。
            G.Font.DrawStringCentered(sb, "香港会议展览中心", 2530 - camX, 300, new Color(244, 196, 48, 200), 1.1f);

            // 仪式大厅（右段 3800~5600）：红毯 + 内墙
            if (5600 - camX > 0)
            {
                Rect(sb, 3800 - camX, 240, 1800, 360, new Color(24, 20, 44));
                Rect(sb, 3800 - camX, 600, 1800, 120, new Color(106, 26, 26));
                Rect(sb, 3800 - camX, 600, 1800, 4, new Color(244, 196, 48, 160));
            }

            // 地面（Kenney CC0 混凝土砖暗色乘调作路面，缺图时回退纯色）
            var ground = G.Assets.Get("kenney_ground");
            if (ground != null)
            {
                var gc = new Color(70, 74, 92);
                for (int gx = -(camX % 54) - 54; gx < Game1.ScreenW; gx += 54)
                {
                    sb.Draw(ground, new Vector2(gx, 600), gc);
                    sb.Draw(ground, new Vector2(gx, 654), gc);
                }
                Rect(sb, 0, 708, Game1.ScreenW, 12, new Color(14, 16, 24));
            }
            else
            {
                Rect(sb, -camX, 600, 5600, 120, new Color(18, 20, 30));
            }
            Rect(sb, -camX, 600, 5600, 3, new Color(70, 76, 100));
            // 四向走动的纵深分层：店前人行道（远道，600~622）与路沿，再往下是马路（中道~近道）
            Rect(sb, 0, 600, Game1.ScreenW, 22, new Color(46, 50, 68));
            Rect(sb, 0, 622, Game1.ScreenW, 2, new Color(92, 98, 128));
            for (int dx = 0; dx < 1280; dx += 90) Rect(sb, dx - camX, 660, 44, 5, new Color(60, 66, 90));

            // 分区标签
            G.Font.DrawString(sb, "湾仔街道", new Vector2(200 - camX, 560), new Color(140, 145, 165), 0.85f);
            G.Font.DrawString(sb, "会展中心广场", new Vector2(1300 - camX, 560), new Color(140, 145, 165), 0.85f);
            G.Font.DrawString(sb, "记者区", new Vector2(2900 - camX, 560), new Color(244, 196, 48, 180), 0.85f);
            G.Font.DrawString(sb, "仪式大厅", new Vector2(3900 - camX, 560), new Color(140, 145, 165), 0.85f);
        }

        /// <summary>记者区闸口：未放行时画成红白警戒栏，并按纵深参与排序</summary>
        protected override void AddExtraDepthDraws(SpriteBatch sb, System.Collections.Generic.List<(float FootY, Action Draw)> list, int camX)
        {
            if (!_gateLocked || _gateDef == null) return;
            int gx = _gateDef.X, gy = _gateDef.Y, gw = _gateDef.W, gh = _gateDef.H;
            list.Add((gy + gh - 4, () =>
            {
                var red = new Color(214, 60, 60);
                var white = new Color(236, 236, 242);
                for (int sy = 0; sy < gh; sy += 16)
                {
                    var c = ((sy / 16) % 2 == 0) ? red : white;
                    sb.Draw(G.Pixel, new Rectangle(gx - camX, gy + sy, gw, Math.Min(16, gh - sy)), c * 0.92f);
                }
                sb.Draw(G.Pixel, new Rectangle(gx - camX - 4, gy - 4, gw + 8, 4), new Color(20, 22, 34));
                sb.Draw(G.Pixel, new Rectangle(gx - camX - 4, gy + gh, gw + 8, 4), new Color(20, 22, 34));
                G.Font.DrawStringCentered(sb, "记者区 · 凭记者证进入", gx + gw / 2f - camX, gy - 34, new Color(244, 196, 48), 0.85f);
            }));
        }

        protected override void DrawCrowd(SpriteBatch sb, int camX)
        {
            bool cheer = G.Consequence.CheerTimer > 0;
            for (int i = 0; i < Def.Crowd.Count; i++)
            {
                var cd = Def.Crowd[i];
                var tex = G.Assets.Get(cd.Sprite);
                if (tex == null) continue;
                float fy = cd.FootY ?? Def.GroundY;
                float sc = Depth.Scale(fy, Def.GroundY);
                float bob = (float)Math.Sin(Time * 2 + i) * 1.5f;
                float jump = cheer ? (float)Math.Abs(Math.Sin(Time * 12 + i * 1.7)) * 12 : 0;
                // 脚底锚点缩放：人群站在后排各自纵深上，远小近大
                sb.Draw(tex, new Vector2(cd.X - camX + tex.Width / 2f, fy + bob - jump), null, Color.White, 0f,
                    new Vector2(tex.Width / 2f, tex.Height), sc, SpriteEffects.None, 0f);
            }
            if (cheer && (int)(Time * 3) % 2 == 0)
                G.Font.DrawStringCentered(sb, "欢呼！", 1900 - camX, 470, new Color(244, 196, 48), 1.3f);
        }

        protected override void DrawSpots(SpriteBatch sb, int camX)
        {
            var marker = G.Assets.Get("spot_marker");
            foreach (var s in Def.Spots)
            {
                bool active = _mech.Spot != null && _mech.Spot.Id == s.Id;
                float fy = s.FootY ?? Def.GroundY;
                float sc = Depth.Scale(fy, Def.GroundY);
                if (marker != null)
                    sb.Draw(marker, new Vector2(s.X - camX, fy), null,
                        active ? Color.White : new Color(244, 196, 48, 160), 0f,
                        new Vector2(marker.Width / 2f, marker.Height), sc, SpriteEffects.None, 0f);
                string stars = new string('★', (int)Math.Round(s.Quality * 3));
                G.Font.DrawStringCentered(sb, $"机位·{s.Name} {stars}", s.X - camX, fy - 44,
                    active ? new Color(120, 255, 140) : new Color(244, 196, 48, 200), 0.8f);
            }
        }

        protected override void DrawFlags(SpriteBatch sb, int camX)
        {
            var pole = G.Assets.Get("flag_pole");
            var cn = G.Assets.Get("flag_cn");
            var hk = G.Assets.Get("flag_hk");
            float p = G.Consequence.FlagProgress;
            int topY = Def.GroundY - 320;
            float flagY = Def.GroundY - 46 - p * 250;
            if (pole != null)
            {
                sb.Draw(pole, new Vector2(4980 - camX, topY), Color.White);
                sb.Draw(pole, new Vector2(5070 - camX, topY), Color.White);
            }
            if (cn != null) sb.Draw(cn, new Vector2(4996 - camX, flagY), Color.White);
            if (hk != null) sb.Draw(hk, new Vector2(5086 - camX, flagY + 8), Color.White);
            if (p >= 1f)
                G.Font.DrawStringCentered(sb, "五星红旗 · 紫荆花旗", 5030 - camX, topY - 30, new Color(244, 196, 48), 0.9f);
        }

        private void UpdateRain(float dt)
        {
            if (G.Consequence.RainIntensity <= 0 || _rain == null) return;
            for (int i = 0; i < _rain.Length; i++)
            {
                _rain[i].Y += _rain[i].Speed * dt;
                _rain[i].X -= 110 * dt;
                if (_rain[i].Y > 720) { _rain[i].Y = -20; _rain[i].X = _rnd.Next(0, 1350); }
            }
        }

        protected override void DrawWeather(SpriteBatch sb)
        {
            float a = G.Consequence.RainIntensity;
            if (a <= 0 || _rain == null) return;
            var c = new Color((byte)170, (byte)190, (byte)230, (byte)(80 * a));
            foreach (var d in _rain)
                sb.Draw(G.Pixel, new Vector2(d.X, d.Y), null, c, -0.15f, Vector2.Zero, new Vector2(2, 13), SpriteEffects.None, 0f);
        }

        protected override void DrawOverlayUI(SpriteBatch sb)
        {
            _viewfinder.Draw(sb, G, _mech, Time);
        }

        protected override void DrawTopUI(SpriteBatch sb)
        {
            _cutscene.Draw(sb, G);
        }
    }
}