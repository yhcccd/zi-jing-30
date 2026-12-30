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
                    return level == 1 ? "提示：零时将到！先去找广场的小女孩（中道），帮她找个看得到的机位。" : "提示：与小女孩对话选「我带你去搵个好机位」，再选一个机位。然后自己进机位：方向键对准旗杆（雨夜手会抖，要稳住），00:00 时机条红心瞬间按 E/Space。";
                return level == 1 ? "提示：距离零时只有 30 秒！进机位后用方向键把十字线压回旗杆中心。" : "提示：准星会随风摆动，趁摆到正中时判断；00:00 时机条 1.7 秒一圈，红心瞬间按 E/Space。错过可重演，但每重演一次扣 13% 机位分。";
            }
            if (!s.Items.Contains("press_pass"))
                return level == 1 ? "提示：向右到广场找祖父林耀祖拿记者证，前面记者区闸口要查证。" : "提示：祖父站在广场中道（footY 654），与他对话两次即可拿到记者证。";
            if (!s.HasFlag("gate_unlocked"))
                return level == 1 ? "提示：带着记者证走到记者区入口的警戒闸口（黄字「记者区·凭记者证进入」），按 E 出示证件放行。" : "提示：闸口在广场右侧 x≈2680，走近后机关提示会变成「E 出示记者证」。";
            if (!s.HasFlag("girl_helped"))
                return level == 1 ? "提示：广场上有个看不到升旗的小女孩，帮她选个机位（情感锚点）。" : "提示：与小女孩对话选机位，然后进入任一黄色机位开始倒计时。全图共 4 个机位，记者区位置分最高。";
            return level == 1 ? "提示：进入黄色机位标记（E）开始拍摄准备。" : "提示：机位内方向键微调对准旗杆，路上铁马要上下绕行；记者区(★★★)位置分最高，大厅旗座侧(≈★★★)次之。";
        }
    }
}