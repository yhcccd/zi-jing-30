namespace Hk30Game.Core
{
    /// <summary>身份代入系统：开场徽章 + NPC以角色称呼玩家</summary>
    public class RoleSystem
    {
        public string RoleName { get; private set; } = "策展人 · 林晓";
        public string BadgeText => "你的身份：" + RoleName;

        public void SetRole(string name) { RoleName = name; }
    }
}