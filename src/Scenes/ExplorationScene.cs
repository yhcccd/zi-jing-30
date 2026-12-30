using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;
using Hk30Game.Entities;
using Hk30Game.UI;

namespace Hk30Game.Scenes
{
    /// <summary>横版探索场景基类：玩家/NPC/互动/拾取/相机/暂停/道具栏/提示</summary>
    public abstract class ExplorationScene : Scene
    {
        protected ChapterDef Def;
        protected Player Player = new();
        protected List<Npc> Npcs = new();
        protected List<Interactable> Interacts = new();
        protected List<Collectible> Collectibles = new();
        protected List<Rectangle> Solids = new();
        protected HUD Hud = new();
        protected DialogueBox DlgBox = new();
        protected InventoryPanel InvPanel = new();
        protected PauseMenu Pause = new();
        protected string Prompt = "";
        protected float Time;

        protected struct Target
        {
            public Npc Npc; public Interactable Inter; public Collectible Collect;
        }

        protected ExplorationScene(Game1 g) : base(g) { }

        protected virtual string HintContext => "chapter1";
        protected virtual bool BlockEsc => false;
        protected virtual bool PlayerLocked => false;

        protected void LoadChapter(string id, float startX)
        {
            Def = G.Data.GetChapter(id);
            G.Camera.WorldWidth = Def.Width;
            Player.Reset(startX, Def.GroundY);
            G.Camera.Reset(Player.X - Game1.ScreenW / 2f);
            Npcs.Clear(); Interacts.Clear(); Collectibles.Clear(); Solids.Clear();
            foreach (var n in Def.Npcs) Npcs.Add(new Npc(n, Def.GroundY));
            foreach (var i in Def.Interactables) Interacts.Add(new Interactable(i));
            foreach (var c in Def.Collectibles)
                Collectibles.Add(new Collectible(c) { Taken = G.State.Items.Contains(c.Item) });
            foreach (var r in Def.Colliders) Solids.Add(new Rectangle(r.X, r.Y, r.W, r.H));
            G.Role.SetRole(Def.Role);
        }

        public override void Update(GameTime gt)
        {
            float dt = (float)gt.ElapsedGameTime.TotalSeconds;
            Time += dt;
            G.State.PlaySeconds += dt;
            G.Hints.Update(dt);

            int action = Pause.Update(G, dt);
            if (action >= 0) HandlePauseAction(action);
            if (Pause.Open) return;

            bool panelWasOpen = InvPanel.Open;
            InvPanel.Update(G);
            if (InvPanel.Open) return;

            if (G.Dialogue.Active) { G.Dialogue.Update(gt); return; }

            if (G.Input.Pressed(Keys.H)) G.Hints.Request(G.State, HintContext);
            if (!panelWasOpen && G.Input.Pressed(Keys.I)) InvPanel.Toggle();
            if (!panelWasOpen && G.Input.Pressed(Keys.Escape) && !BlockEsc) { Pause.Open = true; return; }
            if (G.Input.Pressed(Keys.F1)) { DebugSkip(); return; }
            if (G.Input.Pressed(Keys.F2)) DebugItems();

            Player.Update(dt, G.Input, Def.Width, Def.GroundY, Solids, !PlayerLocked);
            G.Camera.Follow(Player.CenterX, dt);
            foreach (var n in Npcs) n.Update(dt);
            foreach (var c in Collectibles) c.Update(dt);

            // 互动检测
            Prompt = "";
            var target = FindTarget();
            if (target.Collect != null) Prompt = "E 拾取";
            else if (target.Npc != null) Prompt = $"E 与{target.Npc.Def.Name}交谈";
            else if (target.Inter != null) Prompt = target.Inter.Def.Prompt ?? "E 查看";

            if (G.Input.AnyPressed(Keys.E, Keys.Enter) && (target.Npc != null || target.Inter != null || target.Collect != null))
                HandleInteract(target);
        }

        private Target FindTarget()
        {
            var t = new Target();
            float px = Player.CenterX;
            float best = 100f;
            foreach (var c in Collectibles)
            {
                if (c.Taken) continue;
                float d = System.Math.Abs(px - (c.Def.X + 16));
                if (d < 70 && d < best) { best = d; t = new Target { Collect = c }; }
            }
            if (t.Collect != null) return t;
            // 机位优先（窄范围），避免站在机位旁的NPC抢占互动
            best = 40f;
            foreach (var i in Interacts)
            {
                if (i.Def.Type != "spot") continue;
                float d = System.Math.Abs(px - (i.Def.X + i.Def.W / 2f));
                if (d < best) { best = d; t = new Target { Inter = i }; }
            }
            if (t.Inter != null) return t;
            best = 90f;
            foreach (var n in Npcs)
            {
                float d = System.Math.Abs(px - (n.X + n.Def.W / 2f));
                if (d < best) { best = d; t = new Target { Npc = n }; }
            }
            if (t.Npc != null) return t;
            best = 100f;
            foreach (var i in Interacts)
            {
                float d = System.Math.Abs(px - (i.Def.X + i.Def.W / 2f));
                if (d < best) { best = d; t = new Target { Inter = i }; }
            }
            return t;
        }

        protected virtual void HandleInteract(Target t) { }
        protected virtual void DebugSkip() { }
        protected virtual void DebugItems()
        {
            foreach (var kv in G.Inventory.Defs) G.Inventory.Add(kv.Key);
            G.Consequence.AddFloat("调试：已获得全部道具", Player.CenterX, Player.Y - 40, new Color(120, 255, 140));
        }

        protected void HandlePauseAction(int action)
        {
            switch (action)
            {
                case 1:
                    G.Save.Save(G.State);
                    Pause.Toast("已存档");
                    break;
                case 3:
                    G.Save.Save(G.State);
                    G.Scenes.Switch(new TitleScene(G));
                    break;
                case 4:
                    G.Save.Save(G.State);
                    G.Exit();
                    break;
            }
        }

        public override void Draw(GameTime gt, SpriteBatch sb)
        {
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null, null, null);
            DrawWorld(sb);
            sb.End();

            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null, null, null);
            Hud.Draw(sb, G, Def?.Name, CountdownText, Prompt);
            DrawOverlayUI(sb);
            DlgBox.Draw(sb, G);
            if (G.Hints.Showing)
            {
                var lines = G.Font.Wrap(G.Hints.Text, 900);
                int h = 30 + lines.Count * 30;
                sb.Draw(G.Pixel, new Rectangle(170, 64, 940, h), new Color(12, 16, 34, 230));
                sb.Draw(G.Pixel, new Rectangle(170, 64, 4, h), new Color(120, 255, 140));
                float y = 76;
                foreach (var l in lines) { G.Font.DrawString(sb, l, new Vector2(190, y), new Color(200, 255, 210)); y += 30; }
            }
            InvPanel.Draw(sb, G);
            Pause.Draw(sb, G);
            DrawTopUI(sb);
            sb.End();
        }

        protected virtual string CountdownText => "";
        protected virtual void DrawOverlayUI(SpriteBatch sb) { }
        protected virtual void DrawTopUI(SpriteBatch sb) { }

        /// <summary>绘制世界（含相机偏移），供正常渲染与照片截图共用</summary>
        protected void DrawWorld(SpriteBatch sb)
        {
            int camX = G.Camera.IX;
            DrawBackground(sb, camX);
            DrawCrowd(sb, camX);
            foreach (var i in Interacts) i.Draw(sb, G.Assets, camX);
            DrawSpots(sb, camX);
            foreach (var c in Collectibles) c.Draw(sb, G.Assets, camX);
            foreach (var n in Npcs)
            {
                bool near = System.Math.Abs(Player.CenterX - (n.X + n.Def.W / 2f)) < 110;
                n.Draw(sb, G.Assets, G.Font, camX, near);
            }
            Player.Draw(sb, G.Assets, camX);
            DrawFlags(sb, camX);
            DrawWeather(sb);
            G.Consequence.DrawFloats(sb, G.Font, camX);
        }

        protected abstract void DrawBackground(SpriteBatch sb, int camX);
        protected virtual void DrawCrowd(SpriteBatch sb, int camX) { }
        protected virtual void DrawSpots(SpriteBatch sb, int camX) { }
        protected virtual void DrawFlags(SpriteBatch sb, int camX) { }
        protected virtual void DrawWeather(SpriteBatch sb) { }
    }
}