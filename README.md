# VFP_Collection

**E 盘翻出来的 VFP 老项目：源码、打包物、能不能跑，一次讲清。**

这里收的是 2018–2021 年用 Visual FoxPro 写的小项目。能跑的补好运行时和路径，跑不起来的写明卡在哪，Unity 之类的非 VFP 目录只做标注、不混进来。

![太空射击](projects/space-shooter/images/hero.png)

## 项目清单

| 项目 | 原位置 | 类型 | 状态 |
| --- | --- | --- | --- |
| [贪吃蛇](https://github.com/1053278842/VFP_Snake_Game) | `E:\前作VFP` | VFP 6 源码 + exe | ✅ 可用，独立仓库 + Release |
| 贪吃蛇（最终版本） | `E:\最终版本` | exe + VFP6 运行时 | ✅ 可运行，与上面同一份打包 |
| 太空射击 | `E:\VFP初作` | VFP 6 源码 + exe | ✅ 随包启动器自动补齐运行时/表单，可直接玩 |
| VFP9 | `E:\VFP9` | VFP 9 安装目录/示例 | — 不是项目，未纳入 |
| JumpFox | `E:\FoxGame` | Unity | — 非 VFP，未纳入 |
| Tank / Tankgame | `E:\MyGame_Tank`、`E:\Tankgame` | Unity | — 非 VFP，未纳入 |
| Project_Health Bar | `E:\Project_Health Bar` | Unity | — 非 VFP，未纳入 |

> 扫描方式：对 `E:\` 顶层目录做深度 2 的 `.pjx` 搜索，命中 3 个工程：`E:\VFP初作\...\game.pjx`、`E:\前作VFP\My Game.pjx`、`E:\前作VFP\games2_VFP\YUAN\My Game.pjx`。更深的下载/备份目录没有逐个翻，避免把整块 1TB 盘扫一遍。

## 太空射击

- 位置：`projects/space-shooter/`
- 内容：`src/`（表单 1/2/3、图片、工程文件、可移植 `start.prg`）、`packaged/game.exe`、`runtime/`（VFP 6 运行时）
- 启动画面是星空 + 飞船，按钮「出发 / 离开 / 帮助」；游戏里是躲陨石、打目标，胜利显示 `WIN1`。
- 原版两个坑：
  1. `start.prg` 写死 `d:/新建文件夹/表单1.scx`，表单不在这个路径就报错；
  2. 打包目录缺 `VFP6R.DLL`，双击提示 `Cannot locate the Microsoft Visual FoxPro support library`。
- 处理：`runtime/` 已补齐三个 DLL；`packaged/Space_Launcher.exe` 会自动把表单和 DLL 铺到 `D:\新建文件夹`，再启动 `game.exe`，并提供托盘/`Ctrl+Alt+Q` 退出。Release 里是同一个启动器 + 运行时的自解压包。

详见 [docs/space-shooter.md](docs/space-shooter.md)。

## Quick Start

**太空射击**

```powershell
powershell -ExecutionPolicy Bypass -File scripts\run-space-shooter.ps1
```

或者直接从 [Release](https://github.com/1053278842/VFP_Collection/releases) 下载 `Space_Shooter-1.0.0.exe`，解压后运行 `Space_Launcher.exe`。

启动器会：

1. 把 `game.exe`、三个 VFP 6 运行时 DLL、表单和图片复制到 `D:\新建文件夹`（原 exe 写死的位置）；
2. 启动 `game.exe`；
3. 托盘图标 + `Ctrl+Alt+Q` 可随时退出。

**贪吃蛇**

去独立仓库 [VFP_Snake_Game](https://github.com/1053278842/VFP_Snake_Game)，Release 里下载 `Snake_Game-1.0.0.exe`。

## 怎么实现的（太空射击）

```mermaid
flowchart LR
    A["表单1: 出发/离开/帮助"] --> B["表单2: 游戏"]
    B --> C["Timer1/2: 移动飞船与陨石"]
    C --> D["碰撞检测"]
    D --> E{"胜利/失败?"}
    E -- 胜利 --> F["显示 WIN1"]
    E -- 失败 --> B
```

- 飞船、陨石、光效都是 `image`，用 Timer 改 `Top/Left` 做动画。
- 表单 2 里没有 `KeyPress`，操作以按钮/鼠标为主，具体逻辑在 `Timer1` 与 `Command1/2` 的 Click 里。
- 表单 3 是帮助页。

## 目录

```
VFP_Collection/
├── projects/space-shooter/
│   ├── src/            # 表单 1/2/3、图片、game.pjx、start.prg
│   ├── packaged/       # game.exe（VFP 6 编译）
│   ├── runtime/        # VFP6R.DLL / VFP6RCHS.DLL / VFP6RENU.DLL
│   └── images/         # 截图
├── docs/space-shooter.md
├── scripts/run-space-shooter.ps1
└── README.md
```

## 说明

- 源码里的绝对路径、缺失 DLL、VFP 6 的 in-screen 窗口都保留原样，只在文档和运行脚本里做兼容。
- VFP 6 运行时 DLL 是微软再分发组件，这里只为让老项目能跑，不用于其他用途。
- Unity 目录（JumpFox、Tank、Project_Health Bar）不是 VFP 项目，没有收进来。