using Microsoft.Xna.Framework;

namespace Hk30Game.Core
{
    /// <summary>H键渐进提示：根据当前进度给出下一步指引</summary>
    public class HintSystem
    {
        public bool Showing { get; private set; }
        public string Text { get; private set; } = "";
        private float _timer;
        private int _level;

        public void Request(GameState s, string context)
        {
            _level++;
            Text = BuildHint(s, context, _level);
            Showing = true;
            _timer = 7f;
        }

        public void Update(float dt)
        {
            if (!Showing) return;
            _timer -= dt;
            if (_timer <= 0) Showing = false;
        }

        private static string BuildHint(GameState s, string context, int level)
        {
            if (context == "prologue")
            {
                if (!s.Items.Contains("camera_old"))
                    return level == 1 ? "提示：用 ←→↑↓/WASD 四向走动，走近展台按 E 互动。" : "提示：走到右侧展台，按 E 拾取祖父的老相机，即可进入1997年的记忆。";
                return "提示：相机已到手，记忆之门即将开启……";
            }
            // 第1关
            if (s.HasFlag("photo_taken"))
                return "提示：照片已入相册（I 查看）。小剧场结束后返回标题。";
            if (s.HasFlag("countdown_started"))
            {
                if (!s.HasFlag("girl_helped"))
                    return level == 1 ? "提示：零时将至！先去找小女孩（广场中段），帮她找个看得到的机位。" : "提示：与小女孩对话选「我带你去搵个好机位」，再选一个机位。然后自己进入机位，方向键对准旗杆，等时机条按快门。";
                return level == 1 ? "提示：进入黄色机位标记（E），方向键微调对准旗杆。" : "提示：倒计时到00:00会出现时机条，指针到红心瞬间按 E/Space 快门。错过可重试，历史会重演。";
            }
            if (!s.HasFlag("girl_helped"))
                return level == 1 ? "提示：向右走进入会展中心广场，那里有个看不到升旗的小女孩。" : "提示：与小女孩对话并帮她选机位（情感锚点）。之后进入任一黄色机位开始倒计时。广场/记者区/大厅侧三个机位各有优劣。";
            return level == 1 ? "提示：进入黄色机位标记（E）开始拍摄准备。" : "提示：机位内用方向键对准旗杆，零时出现时机条，红心瞬间按 E/Space。记者区机位位置分最高。";
        }
    }
}