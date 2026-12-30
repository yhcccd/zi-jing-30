using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;

namespace Hk30Game.Scenes
{
    /// <summary>标题画面：开始/继续/操作说明 + 通关横幅</summary>
    public class TitleScene : Scene
    {
        private int _sel;
        private bool _showControls;
        private float _t;
        private string[] _items;

        public TitleScene(Game1 g) : base(g) { }

        public override void OnEnter()
        {
            _sel = 0;
            _showControls = false;
            bool hasSave = G.Save.HasSave();
            _items = hasSave ? new[] { "开始游戏", "继续游戏", "操作说明" } : new[] { "开始游戏", "操作说明" };
            G.Role.SetRole("策展人 · 林晓");
        }

        public override void Update(GameTime gt)
        {
            _t += (float)gt.ElapsedGameTime.TotalSeconds;
            var input = G.Input;

            if (_showControls)
            {
                if (input.AnyPressed(Keys.Escape, Keys.E, Keys.Enter)) _showControls = false;
                return;
            }

            if (input.Pressed(Keys.Up)) _sel = (_sel + _items.Length - 1) % _items.Length;
            if (input.Pressed(Keys.Down)) _sel = (_sel + 1) % _items.Length;

            bool confirm = input.AnyPressed(Keys.E, Keys.Enter, Keys.Space);
            if (input.MouseLeftPressed)
            {
                for (int i = 0; i < _items.Length; i++)
                {
                    if (new Rectangle(540, 420 + i * 60, 200, 48).Contains(input.MousePos)) { _sel = i; confirm = true; }
                }
            }
            if (!confirm) return;

            string choice = _items[_sel];
            if (choice == "开始游戏")
            {
                G.State.Reset();
                G.Consequence.Reset();
                G.Scenes.Switch(new PrologueScene(G));
            }
            else if (choice == "继续游戏")
            {
                if (G.Save.TryLoad(G.State))
                {
                    G.Photos.RestoreThumbnails();
                    G.Consequence.Reset();
                    if (G.State.PrologueDone) G.Scenes.Switch(new Chapter1997Scene(G));
                    else G.Scenes.Switch(new PrologueScene(G));
                }
            }
            else if (choice == "操作说明") _showControls = true;
        }

        public override void Draw(GameTime gt, SpriteBatch sb)
        {
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null, null, null);
            var bg = G.Assets.Get("title_bg");
            if (bg != null) sb.Draw(bg, new Rectangle(0, 0, Game1.ScreenW, Game1.ScreenH), Color.White);
            sb.Draw(G.Pixel, new Rectangle(0, 0, Game1.ScreenW, Game1.ScreenH), new Color(5, 6, 14, 90));

            // 标题
            float pulse = 1f + (float)System.Math.Sin(_t * 1.5) * 0.01f;
            G.Font.DrawStringCentered(sb, "紫荆三十载", Game1.ScreenW / 2f, 130, new Color(244, 196, 48), 3.2f * pulse);
            G.Font.DrawStringCentered(sb, "庆祝香港回归祖国30周年 · 1997 — 2027", Game1.ScreenW / 2f, 250, new Color(230, 235, 245), 1.15f);
            G.Font.DrawStringCentered(sb, "你不是旁观历史，而是亲手经历历史。", Game1.ScreenW / 2f, 292, new Color(180, 185, 200), 0.95f);

            // 通关横幅
            if (G.State.Chapter1Completed)
            {
                sb.Draw(G.Pixel, new Rectangle(440, 340, 400, 40), new Color(40, 30, 10, 220));
                G.Font.DrawStringCentered(sb, "★ 第1关「1997回归之夜」已完成", Game1.ScreenW / 2f, 348, new Color(244, 196, 48), 1f);
            }

            // 菜单
            for (int i = 0; i < _items.Length; i++)
            {
                bool sel = i == _sel;
                var c = sel ? new Color(244, 196, 48) : new Color(210, 215, 230);
                if (sel) sb.Draw(G.Pixel, new Rectangle(520, 420 + i * 60, 240, 48), new Color(25, 30, 56, 230));
                G.Font.DrawStringCentered(sb, (sel ? "＞ " : "") + _items[i], Game1.ScreenW / 2f, 428 + i * 60, c, 1.3f);
            }

            G.Font.DrawStringCentered(sb, "↑↓ 选择 · E 确认 · 鼠标可点击", Game1.ScreenW / 2f, 640, new Color(140, 145, 160), 0.9f);
            G.Font.DrawString(sb, "MVP原型 · 第1关「1997回归之夜」摄影记者", new Vector2(16, 686), new Color(110, 115, 135), 0.8f);

            if (_showControls) DrawControls(sb);
            sb.End();
        }

        private void DrawControls(SpriteBatch sb)
        {
            sb.Draw(G.Pixel, new Rectangle(0, 0, Game1.ScreenW, Game1.ScreenH), new Color(5, 6, 14, 200));
            int x = 240, y = 90, w = 800, h = 540;
            sb.Draw(G.Pixel, new Rectangle(x, y, w, h), new Color(14, 18, 38, 250));
            sb.Draw(G.Pixel, new Rectangle(x, y, w, 3), new Color(244, 196, 48));
            G.Font.DrawStringCentered(sb, "操作说明", x + w / 2f, y + 22, new Color(244, 196, 48), 1.4f);
            string[] lines =
            {
                "←→↑↓ / WASD    四向走动（↑↓=街道纵深）",
                "Space / E       快门（时机条出现时）",
                "E / Enter       互动 / 对话 / 确认 / 快门",
                "方向键          取景框内微调对准旗杆",
                "I               道具栏 / 相册（记忆碎片）",
                "H               渐进提示",
                "ESC             暂停 / 退出机位",
                "",
                "第1关玩法：你是摄影记者。走到黄色机位标记按 E，",
                "方向键对准旗杆；零时出现时机条，",
                "指针到红心瞬间按快门。评价=位置+对准+时机。",
                "帮小女孩找到机位，她就能看到升旗。",
            };
            float ly = y + 76;
            foreach (var l in lines) { G.Font.DrawString(sb, l, new Vector2(x + 50, ly), Color.White, 0.95f); ly += 34; }
            G.Font.DrawStringCentered(sb, "E / ESC 返回", x + w / 2f, y + h - 40, new Color(140, 145, 160), 0.9f);
        }
    }
}