# 太空射击（VFP初作）

原位置：`E:\VFP初作\新建文件夹\新建文件夹` 和 `...\start`。

## 它是什么

一个 VFP 6 写的太空射击小游戏：

- 表单 1：星空背景 + 飞船 + 「出发 / 离开 / 帮助」三个按钮。
- 表单 2：游戏主界面，`plane` 是飞船，`x1/x2/y1/y2/z1/z2` 是陨石/目标，`Timer1` 等驱动移动与碰撞，`WIN1` 是胜利图。
- 表单 3：帮助页。

## 为什么原来跑不起来

1. **缺核心运行库**：`start` 目录只有 `VFP6RCHS.DLL`、`VFP6RENU.DLL`，没有 `VFP6R.DLL`，双击提示 `Cannot locate the Microsoft Visual FoxPro support library`。
2. **表单路径写死**：`start.prg` 里是 `do form d:/新建文件夹/表单1.scx`，表单不在 `D:\新建文件夹` 就报「文件不存在」。

## 现在怎么跑

```powershell
powershell -ExecutionPolicy Bypass -File scripts\run-space-shooter.ps1
```

脚本做三件事：

1. 检查 `projects\space-shooter\runtime\` 下的 `VFP6R.DLL`、`VFP6RCHS.DLL`、`VFP6RENU.DLL`；
2. 把 `projects\space-shooter\src\` 里的表单、图片复制到 `D:\新建文件夹`；
3. 用 `packaged\game.exe` 启动。

关闭窗口后如果进程还在，用任务管理器结束 `game.exe`；这个老 exe 没有写退出逻辑。

## 想彻底摆脱 `D:\新建文件夹`

`src\start.prg` 已经改成可移植版本：

```foxpro
local cDir
cDir = justpath(sys(16))
if empty(cDir)
  cDir = curdir()
endif
set default to (cDir)
do form 表单1.scx
read events
```

用 VFP 6/9 新建工程，把 `start.prg` 和 `表单1.scx`～`表单3.scx` 加进去，主程序设为 `start.prg`，`BUILD EXE` 出来的新 exe 就不再依赖 `D:` 盘。

## 文件说明

| 路径 | 内容 |
| --- | --- |
| `src/表单1.scx` | 主菜单（出发/离开/帮助） |
| `src/表单2.scx` | 游戏主界面 |
| `src/表单3.scx` | 帮助 |
| `src/game.pjx` | 原 VFP 6 工程 |
| `src/start.prg` | 可移植入口 |
| `src/*.bmp/jpg/gif/png` | 飞船、陨石、星空、胜利图 |
| `packaged/game.exe` | 原 VFP 6 编译产物 |
| `runtime/*.DLL` | VFP 6 运行时 |

## 已知问题

- 原 exe 的 `start.prg` 是编译进去的，仍然认 `D:\新建文件夹`，所以脚本必须复制表单。
- 表单 2 没有 `KeyPress`，操作以按钮/鼠标为主；具体手感以源码为准。
- 高 DPI 下 VFP 会被系统缩放，画面可能略糊。