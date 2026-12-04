# VFP_Collection

这里收的是 2018 年用 Visual FoxPro 写的小游戏项目。

![太空射击](projects/space-shooter/images/hero.png)

## 太空射击

- 位置：`projects/space-shooter/`
- 内容：`src/`（表单 1/2/3、图片、工程文件、可移植 `start.prg`）、`packaged/game.exe`、`runtime/`（VFP 6 运行时）
- 启动画面是星空 + 飞船，按钮「出发 / 离开 / 帮助」；游戏里是躲陨石、打目标，胜利显示 `WIN1`。
- 原版问题：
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
