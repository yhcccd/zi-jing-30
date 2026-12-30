# 紫荆三十载

> 庆祝香港回归祖国 30 周年 · 横版像素叙事游戏
> 第 1 关：**1997 回归之夜** — 你是摄影记者林晓，在雨夜湾仔亲历零时升旗的历史瞬间。

## 玩法

- 控制摄影记者在湾仔街道探索，与祖父、报摊主、小女孩等人物对话。
- **四向走动**：街道分远、中、近三条纵深道——店前人行道（报摊/钟/伞架/电视墙）、街心（小女孩/祖父）、马路近道（拍摄机位）。要互动就得走到对应纵深；走到前面时人物透视变大，走到后面时变小，并按脚底前后遮挡。
- 选择最佳**机位**，在倒计时归零、国旗升起的**零时**按下快门，捕捉完美照片。
- 选择影响剧情走向与他人命运——你拍下的，不仅是一张照片。
- **加长关卡（世界宽 5600）**：湾仔街道 → 会展中心广场 → 记者区（x=2680 闸口，凭祖父给的**记者证**按 E 放行）→ 仪式大厅（旗杆 x≈5030）。沿途 5 道黄黑**铁马**逼你上下绕行（B1/B3/B5 走远道、B2/B4 走中道）。
- **高难度拍摄**：进入首个机位后只有 **30 秒**到零时；准星受「雨夜手抖」影响在两轴摆动、微调速度 85px/s、对准半径 120px；零时时机条 **1.7 秒**一圈，红心瞬间按 E/空格；错过可重演（12 秒），但每重演一次**机位位置分打 87 折**（最低 60%）。全图 4 个机位：广场 ★★(70) / 记者区 ★★★(100) / 大厅侧 ★★★(85) / 旗座侧 ★★★(95)。

## 操作

| 按键 | 功能 |
|------|------|
| ← → 或 A D | 左右走动（沿街横向） |
| ↑ 或 W | 向街道远处走（店前，纵深变小） |
| ↓ 或 S | 向镜头近处走（马路，纵深变大） |
| E | 对话 / 互动 / 推进对话 |
| 空格 / E | 快门（时机条出现时） |
| 方向键 / WASD | 机位取景框内微调对准旗杆（此时走位锁定） |
| I | 道具 / 相册 |
| H | 操作提示 |
| ESC | 暂停 |
| Enter / E / 空格 | 菜单确认 |

## 运行（无需安装 .NET）

双击项目根目录的 **`启动游戏.bat`** 即可运行自包含版本。

若 bat 找不到 exe，在项目目录执行：

```powershell
$env:DOTNET_ROOT = "$env:USERPROFILE\.dotnet"
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
dotnet publish src -c Release -r win-x64 --self-contained true -o publish
```

## 构建

```powershell
dotnet build src -c Release
```

- 引擎：MonoGame 3.8（DesktopGL）
- 运行时：.NET 8 / C# 12
- 字体：Fusion Pixel Font 12px zh_hans（OFL 1.1，MGCB 构建，18pt=24px 像素格×2）

## 项目结构

```
src/
  Core/        输入、存档、对话、资产、后果系统等基础设施
  Entities/    玩家、NPC、人群
  Mechanics/   摄影机制（机位/对准/时机/评分）
  Scenes/      标题、序章、第1关等场景
  UI/          取景框、对话框、相册等界面
  Assets/      精灵图 / 字体（运行时按文件名加载，换图不改代码）
assets_manifest.json   素材来源与许可清单
tools/                 冒烟测试脚本
```

## 素材许可

- 角色像素图（Yuppie Psycho 风格）、城市道具、旗帜、展台/画卷：程序化生成，自产 CC0。
- 夜空云层、维港水面、路面砖：**Kenney Pixel Platformer（CC0）**，×3 最近邻放大 + 暗色乘调融入雨夜。
- 第一关街景 `street_shops.png`（湾仔街道 + 广场外景，x 0~2600）：**Cyberpunk Street Environment by ansimuz (Luis Zuno) — CC-BY 3.0**，取 `layers/foreground.png` ×3 最近邻平铺。
  - 来源：https://opengameart.org/content/cyberpunk-street-environment （作者发布页：https://ansimuz.itch.io/cyberpunk-street-environment）
  - 署名文本：`Cyberpunk Street Environment by ansimuz — CC-BY 3.0 (https://opengameart.org/content/cyberpunk-street-environment)`
- 字体：**Fusion Pixel Font 12px proportional zh_hans by TakWolf — SIL OFL 1.1**（https://github.com/TakWolf/fusion-pixel-font ），许可文本见 `src/Assets/Fonts/FusionPixel_OFL.txt`；SpriteFont 以 18pt（=24px，12px 像素格 ×2）渲染保清晰。

详见 [assets_manifest.json](./assets_manifest.json)。
可替换的免费素材来源（CC0 / OFL，可署名、非商用）见 [素材替换清单.md](./素材替换清单.md)。

## 创作思路

见 [CREATIVE_NOTES.md](./CREATIVE_NOTES.md)。
