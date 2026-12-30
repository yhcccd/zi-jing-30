using Microsoft.Xna.Framework;

namespace Hk30Game.Core
{
    /// <summary>
    /// 四向走动的纵深轴（↑向远 / ↓向近）统一规则。
    /// 地面地平线 GroundY，可走动纵深带 = [GroundY+TopPad, GroundY+TopPad+BandPx]；
    /// 越远（脚底 Y 越小）画得越小，越近（Y 越大）画得越大。
    /// 街道物件按纵深分三条道：远道(店前) / 中道 / 近道(马路)，互动要求玩家脚底与物件脚底纵向对齐。
    /// </summary>
    public static class Depth
    {
        public const int TopPad = 10;      // 可走动带起点相对 GroundY 下移（避免走到人群背后）
        public const int BandPx = 100;     // 可走动带高度
        public const int Tolerance = 30;   // 互动允许的纵深误差（脚底 Y 差），约等于一条道的宽度
        public const float MinScale = 0.90f, MaxScale = 1.10f;

        public static int Top(int groundY) => groundY + TopPad;
        public static int Bottom(int groundY) => groundY + TopPad + BandPx;

        /// <summary>按脚底 Y 计算透视缩放。</summary>
        public static float Scale(float footY, int groundY)
        {
            float t = MathHelper.Clamp((footY - Top(groundY)) / (float)BandPx, 0f, 1f);
            return MathHelper.Lerp(MinScale, MaxScale, t);
        }

        /// <summary>脚底 Y 是否立在可走动纵深带内（墙上的挂件/旗杆等不在带内，按横向判定即可）。</summary>
        public static bool InBand(float footY, int groundY)
            => footY >= Top(groundY) - 4 && footY <= Bottom(groundY) + 4;
    }
}
