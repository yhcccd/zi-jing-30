using System.Collections.Generic;

namespace Hk30Game.Core
{
    /// <summary>道具栏：拾取/查看/使用（I键）</summary>
    public class Inventory
    {
        public class ItemDef
        {
            public string Id, Name, Desc, Icon;
            public ItemDef(string id, string name, string desc, string icon) { Id = id; Name = name; Desc = desc; Icon = icon; }
        }

        public readonly Dictionary<string, ItemDef> Defs = new()
        {
            ["camera_old"] = new ItemDef("camera_old", "老相机", "祖父林耀祖的旧相机。按下快门，就能进入记忆、成为那一刻的当事人。", "camera_old"),
            ["press_pass"] = new ItemDef("press_pass", "记者证", "1997年回归仪式采访证。凭证进入记者区机位。", "press_pass"),
            ["newspaper"] = new ItemDef("newspaper", "号外报纸", "《号外》：听日就系大日子！1997年7月1日，香港回归祖国。", "newspaper"),
        };

        private readonly Game1 _g;
        public Inventory(Game1 g) { _g = g; }

        public bool Has(string id) => _g.State.Items.Contains(id);
        public void Add(string id)
        {
            if (!Has(id) && Defs.ContainsKey(id)) _g.State.Items.Add(id);
        }
        public List<ItemDef> Owned()
        {
            var list = new List<ItemDef>();
            foreach (var id in _g.State.Items) if (Defs.TryGetValue(id, out var d)) list.Add(d);
            return list;
        }
    }
}