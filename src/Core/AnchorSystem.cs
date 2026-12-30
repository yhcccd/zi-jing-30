namespace Hk30Game.Core
{
    /// <summary>情感锚点系统：小女孩的故事因玩家行动而改变</summary>
    public class AnchorSystem
    {
        /// <summary>玩家是否已帮小女孩找到机位</summary>
        public bool GirlHelped(GameState s) => s.HasFlag("girl_helped");

        /// <summary>升旗后是否应触发专属对白</summary>
        public bool ShouldPlayGirlAfter(GameState s) =>
            s.HasFlag("girl_helped") && s.HasFlag("photo_taken") && !s.HasFlag("girl_after_done");

        /// <summary>带小女孩去的机位对应的旗标</summary>
        public static string SpotFlag(string spotId) => "girl_at_" + spotId;
    }
}