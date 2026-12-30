using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;

namespace Hk30Game.UI
{
    /// <summary>ESC暂停菜单：继续/存档/操作说明/返回标题/退出</summary>
    public class PauseMenu
    {
        public bool Open;
        public bool ShowControls;
        private int _sel;
        private string _toast = "";
        private float _toastT;
        private static readonly string[] Items = { "继续游戏", "存档", "操作说明", "返回标题", "退出游戏" };

        public void Toast(string msg) { _toast = msg; _toastT = 2.5f; }

        /// <summary>返回动作：-1无 0继续 1存档 2说明 3标题 4退出</summary>
        public int Update(Game1 g, float dt)
        {
            if (_toastT > 0) _toastT -= dt;
            if (!Open) return -1;
            var input = g.Input;

            if (ShowControls)
            {
                if (input.AnyPressed(Keys.Escape, Keys.E, Keys.Enter)) ShowControls = false;
                return -1;
            }
            if (input.Pressed(Keys.Escape)) { Open = false; return 0; }
            if (input.Pressed(Keys.Up)) _sel = (_sel + Items.Length - 1) % Items.Length;
            if (input.Pressed(Keys.Down)) _sel = (_sel + 1) % Items.Length;
            if (input.AnyPressed(Keys.E, Keys.Enter))
            {
                switch (_sel)
                {
                    case 0: Open = false; return 0;
                    case 1: return 1;
                    case 2: ShowControls = true; return 2;
                    case 3: Open = false; return 3;
                    case 4: return 4;
                }
            }
            // 鼠标点击
            if (input.MouseLeftPressed)
            {
                for (int i = 0; i < Items.Length; i++)
                {
                    var r = new Rectangle(540, 268 + i * 56, 200, 44);
                    if (r.Contains(input.MousePos)) { _sel = i; }
                }
            }
            return -1;
        }

        public void Draw(SpriteBatch sb, Game1 g)
        {
            if (!Open) return;
            sb.Draw(g.Pixel, new Rectangle(0, 0, Game1.ScreenW, Game1.ScreenH), new Color(5, 6, 14, 190));

            if (ShowControls)
            {
                int x = 240, y = 100, w = 800, h = 520;
                sb.Draw(g.Pixel, new Rectangle(x, y, w, h), new Color(14, 18, 38, 250));
                sb.Draw(g.Pixel, new Rectangle(x, y, w, 3), new Color(244, 196, 48));
                g.Font.DrawStringCentered(sb, "操作说明", x + w / 2f, y + 24, new Color(244, 196, 48), 1.4f);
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
                    "摄影玩法：走到黄色机位标记按 E 进入机位，",
                    "方向键对准旗杆；零时出现时机条，",
                    "指针到红心瞬间按快门。照片评价=位置+对准+时机。",
                    "",
                    "帮小女孩找到机位，她就能看到升旗。",
                };
                float ly = y + 80;
                foreach (var l in lines) { g.Font.DrawString(sb, l, new Vector2(x + 50, ly), Color.White, 0.95f); ly += 32; }
                g.Font.DrawStringCentered(sb, "E / ESC 返回", x + w / 2f, y + h - 40, new Color(140, 145, 160), 0.9f);
                return;
            }

            g.Font.DrawStringCentered(sb, "暂停", Game1.ScreenW / 2f, 180, new Color(244, 196, 48), 1.8f);
            for (int i = 0; i < Items.Length; i++)
            {
                bool sel = i == _sel;
                var c = sel ? new Color(244, 196, 48) : new Color(200, 205, 220);
                if (sel) sb.Draw(g.Pixel, new Rectangle(520, 268 + i * 56, 240, 44), new Color(30, 36, 64));
                g.Font.DrawStringCentered(sb, (sel ? "＞ " : "") + Items[i], Game1.ScreenW / 2f, 276 + i * 56, c, 1.15f);
            }
            if (_toastT > 0)
                g.Font.DrawStringCentered(sb, _toast, Game1.ScreenW / 2f, 580, new Color(120, 255, 140), 1f);
        }
    }
}