using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;

namespace Hk30Game.UI
{
    /// <summary>道具栏 + 相册（碎片）面板，I 开关</summary>
    public class InventoryPanel
    {
        public bool Open;
        public int Tab;          // 0道具 1相册
        public int Selected;

        public void Toggle() { Open = !Open; Selected = 0; }

        public void Update(Game1 g)
        {
            if (!Open) return;
            var input = g.Input;
            if (input.Pressed(Keys.I) || input.Pressed(Keys.Escape)) { Open = false; return; }
            if (input.Pressed(Keys.Left) || input.Pressed(Keys.A)) Selected = MathHelper.Max(0, Selected - 1);
            if (input.Pressed(Keys.Right) || input.Pressed(Keys.D)) Selected++;
            if (input.Pressed(Keys.Up) || input.Pressed(Keys.W)) Tab = 0;
            if (input.Pressed(Keys.Down) || input.Pressed(Keys.S)) Tab = 1;
            if (input.Pressed(Keys.Tab)) { Tab = 1 - Tab; Selected = 0; }
        }

        public void Draw(SpriteBatch sb, Game1 g)
        {
            if (!Open) return;
            sb.Draw(g.Pixel, new Rectangle(0, 0, Game1.ScreenW, Game1.ScreenH), new Color(5, 6, 14, 180));
            int x = 140, y = 80, w = 1000, h = 560;
            sb.Draw(g.Pixel, new Rectangle(x, y, w, h), new Color(14, 18, 38, 245));
            sb.Draw(g.Pixel, new Rectangle(x, y, w, 3), new Color(244, 196, 48));

            // 标签页
            string[] tabs = { "道具栏", "相册 · 记忆碎片" };
            for (int i = 0; i < 2; i++)
            {
                var c = Tab == i ? new Color(244, 196, 48) : new Color(140, 145, 160);
                g.Font.DrawString(sb, tabs[i], new Vector2(x + 30 + i * 240, y + 18), c, 1.1f);
                if (Tab == i) sb.Draw(g.Pixel, new Rectangle(x + 30 + i * 240, y + 52, 180, 3), c);
            }
            g.Font.DrawString(sb, "Tab 切换 · ←→ 选择 · I 关闭", new Vector2(x + w - 320, y + 22), new Color(120, 125, 145), 0.85f);

            if (Tab == 0)
            {
                var items = g.Inventory.Owned();
                if (items.Count == 0)
                    g.Font.DrawString(sb, "（空空如也。去探索场景拾取道具吧。）", new Vector2(x + 40, y + 100), new Color(160, 165, 180));
                for (int i = 0; i < items.Count; i++)
                {
                    int ix = x + 40 + (i % 4) * 240, iy = y + 90 + (i / 4) * 150;
                    bool sel = i == Selected;
                    sb.Draw(g.Pixel, new Rectangle(ix, iy, 220, 130), sel ? new Color(40, 48, 80) : new Color(22, 28, 52));
                    if (sel) sb.Draw(g.Pixel, new Rectangle(ix, iy, 220, 3), new Color(244, 196, 48));
                    var icon = g.Assets.Get(items[i].Icon);
                    if (icon != null) sb.Draw(icon, new Vector2(ix + 16, iy + 16), null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                    g.Font.DrawString(sb, items[i].Name, new Vector2(ix + 96, iy + 24), Color.White);
                    var descLines = g.Font.Wrap(items[i].Desc, 200, 0.75f);
                    float dy = iy + 56;
                    foreach (var l in descLines) { g.Font.DrawString(sb, l, new Vector2(ix + 12, dy), new Color(170, 175, 190), 0.75f); dy += 22; }
                }
            }
            else
            {
                var photos = g.State.Photos;
                if (photos.Count == 0)
                    g.Font.DrawString(sb, "（还没有照片。碎片=你亲手拍下的照片。）", new Vector2(x + 40, y + 100), new Color(160, 165, 180));
                for (int i = 0; i < photos.Count; i++)
                {
                    int ix = x + 40 + (i % 3) * 320, iy = y + 90 + (i / 3) * 230;
                    var p = photos[i];
                    sb.Draw(g.Pixel, new Rectangle(ix, iy, 300, 210), new Color(22, 28, 52));
                    if (g.Photos.Thumbnails.TryGetValue(p.Id, out var tex))
                        sb.Draw(tex, new Rectangle(ix + 10, iy + 10, 280, 158), Color.White);
                    else
                        sb.Draw(g.Pixel, new Rectangle(ix + 10, iy + 10, 280, 158), new Color(40, 44, 66));
                    var rc = p.Rating == "完美" ? new Color(244, 196, 48) : new Color(190, 195, 210);
                    g.Font.DrawString(sb, $"碎片{i + 1} · {p.Rating}照片", new Vector2(ix + 12, iy + 174), rc, 0.9f);
                    g.Font.DrawString(sb, p.Caption, new Vector2(ix + 12, iy + 196), new Color(170, 175, 190), 0.75f);
                }
            }
        }
    }
}