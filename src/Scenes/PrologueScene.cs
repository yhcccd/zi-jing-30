using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hk30Game.Core;
using Hk30Game.Entities;

namespace Hk30Game.Scenes
{
    /// <summary>序章：2027博物馆教学（并入第1关开头）</summary>
    public class PrologueScene : ExplorationScene
    {
        public PrologueScene(Game1 g) : base(g) { }

        protected override string HintContext => "prologue";

        public override void OnEnter()
        {
            LoadChapter("prologue", 120);
            G.Consequence.Reset();
            G.Dialogue.OnAction = HandleAction;
            G.Dialogue.OnClosed = null;
            if (!G.State.HasFlag("tutorial_done"))
                G.Dialogue.Start("curator_intro");
        }

        public override void OnExit()
        {
            G.Dialogue.OnAction = null;
            G.Dialogue.OnClosed = null;
        }

        protected override void HandleInteract(Target t)
        {
            if (t.Collect != null)
            {
                t.Collect.Taken = true;
                G.Dialogue.Start(t.Collect.Def.Dialogue ?? "camera_pickup");
                return;
            }
            if (t.Npc != null)
            {
                G.Dialogue.Start(t.Npc.Def.Id == "curator" && G.State.HasFlag("tutorial_done")
                    ? "curator_talk" : t.Npc.Def.Dialogue);
                return;
            }
            if (t.Inter != null && !string.IsNullOrEmpty(t.Inter.Def.Dialogue))
                G.Dialogue.Start(t.Inter.Def.Dialogue);
        }

        private void HandleAction(string action)
        {
            if (action == "give_camera")
            {
                G.Inventory.Add("camera_old");
                G.State.PrologueDone = true;
                G.Save.Save(G.State);
                // 闪光转场进入1997
                G.Scenes.Switch(new Chapter1997Scene(G), true, true);
            }
        }

        protected override void DebugSkip()
        {
            G.State.PrologueDone = true;
            G.Inventory.Add("camera_old");
            G.Scenes.Switch(new Chapter1997Scene(G));
        }

        protected override void DrawBackground(SpriteBatch sb, int camX)
        {
            var bg = G.Assets.Get("museum_bg");
            if (bg != null) sb.Draw(bg, new Vector2(-camX, 0), Color.White);
        }
    }
}