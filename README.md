# TransWin

**中文** | [English](#english)

把任意 Windows 窗口整窗调成半透明，直接透出后面的壁纸——就是程序卡死时那种「幽灵窗口」的观感，只是这次是你能随时开关的。

**不做模糊**，不是 Mica/亚克力那种给背景上色的效果，而是真把窗口本身的不透明度降下去（`WS_EX_LAYERED` + `SetLayeredWindowAttributes`）。

单文件 exe，不装运行时、不需要管理员权限，**Windows 10 1809+ / Windows 11**。

![icon](assets/icon.png)

## 超小体量 · 超低占用

一个只有 **约 54 KB** 的 exe，没有安装程序、没有依赖库、没有后台服务，双击即用，托盘里一个小图标就干完了所有事。

| 指标 | 实测值 |
|---|---|
| 程序文件 | **53.5 KB**（中文版 54,784 字节）/ **54 KB**（英文版 55,296 字节） |
| 发布包 | **约 50 KB**（zip，含 exe + 诊断工具 + 说明） |
| 安装 / 依赖 | **无**。免安装单文件；不打包运行时，复用系统自带的 .NET Framework 4.8 |
| 常驻内存（专用） | **约 28 MB** |
| 工作集（含共享框架页） | 约 37 MB |
| 空闲 CPU | **0%**（5 秒采样 CPU 用时 0.000 秒） |
| 线程 / 句柄 | 4 个线程 / 约 260 个句柄 |
| 管理员权限 | 不需要 |

对比动辄上百 MB 的 Electron 同类工具，这个工具只占用一个看图小软件的内存，换来的是整窗透明、滚轮/热键调节、任务栏透明和开机自启全部功能。

## 功能

- **标题栏滚轮调透明度**：鼠标停在窗口标题栏上滚轮，上滚更清晰、下滚更透明
- **自绘标题栏也认**：QQ、Docker、Chrome/Electron 这类把标题栏画在客户区里的程序同样能调
- **触控板适配**：一次滑动产生的几十个小 `delta` 事件会累计成一格，不会一划冲到极限
- **键盘快捷键**：`Alt+↑` / `Alt+↓` 调透明度，`Ctrl+Alt+Shift+R` 恢复 100%，`Ctrl+Alt+Shift+T` 循环档位
- **任务栏透明**：托盘菜单一键开/关 Windows 自带的「透明效果」，背景半透、图标和文字始终保持不透明
- **开机自启**：托盘菜单一键开关，写 `HKCU\...\Run`，不碰系统目录
- **托盘菜单**：窗口诊断、任务栏透明（系统透明效果）、开机自启、恢复全部
- **单实例**、Per-Monitor V2 DPI 感知、普通权限运行
- **约 54 KB 单文件、免安装、零依赖、空闲 0% CPU、常驻约 28 MB**
- 文档与界面中英双语

## 快速开始

1. 到 [Releases](https://github.com/SWSP-Git/TransWin/releases) 下载最新的 `TransWin-v*.zip`，解压
2. 双击 `TransWin.exe`（不弹窗口，托盘里多一个蓝色小图标）
3. 点一下要调的窗口，按 `Alt+↓` 试试；或者把鼠标放到标题栏上滚轮

**两个语言版本，平行发布**：每个 Release 同时提供 `TransWin-vX.Y.Z-zh.zip`（中文界面）和 `TransWin-vX.Y.Z-en.zip`（英文界面）。
两者版本号完全相同、功能完全一致，只是界面语言不同，按需下载其中一个即可。

详细说明见 [使用说明.txt](使用说明.txt)（中英双语）。

## 用法

### 鼠标

| 操作 | 效果 |
|---|---|
| 光标停在**标题栏**上滚轮 | 上滚更清晰，下滚更透明 |
| 光标停在**任务栏**上滚轮 | 不处理；任务栏透明请用托盘菜单的开关 |

窗口正文里滚动不受影响；按住鼠标左/右键时不拦截，避免干扰拖拽和框选。

### 键盘（不依赖鼠标位置）

| 按键 | 效果 |
|---|---|
| `Alt + ↑` | 更不透明（+15，约 6%） |
| `Alt + ↓` | 更透明（-15，最透明到 90%，即 alpha 26） |
| `Ctrl + Alt + Shift + R` | 当前窗口恢复 100% |
| `Ctrl + Alt + Shift + T` | 循环档位 100% / 86% / 75% / 63% / 51% |

`Alt+↑/↓` 若被其它程序占用，会自动退到 `Alt+Shift+↑/↓`，再退到 `Ctrl+Alt+↑/↓`。
当前实际生效的绑定可以看托盘右键菜单，或者 `%TEMP%\TransWin.status` 里的 `up=` / `down=`。

> 注意：`Alt+↑` / `Alt+↓` 被全局注册后，资源管理器里的「上一级目录」快捷键会失效。

### 托盘菜单

- **诊断当前窗口**：给出这个窗口能不能变半透明的结论和原因
- **任务栏透明（系统透明效果）**：勾选即开/关 Windows 的透明效果，图标保持不透明
- **开机自启（登录 Windows 时运行）**：勾选即开启
- **恢复全部窗口不透明**

### 命令行

```
TransWin.exe 0x00123456 180      设置指定窗口不透明度（0-255）后退出
TransWin.exe --diag 0x00123456   诊断窗口
TransWin.exe --taskbar on|off|status  任务栏透明（系统透明效果）开 / 关 / 查询
TransWin.exe --autostart on      开启开机自启（off / status）
```

`--taskbar status` / `--autostart status` 退出码：0 = 已开启，3 = 未开启。

## 工作原理

- **整窗透明**：给窗口加 `WS_EX_LAYERED`，再用 `SetLayeredWindowAttributes(hwnd, 0, alpha, LWA_ALPHA)`。这是唯一能对**别的进程**的窗口做整窗 alpha 的公开机制。
  DWM 的 Mica/亚克力只给窗口背后上色，改不了不透明的内容；`DWMWA_REDIRECTIONBITMAP_ALPHA` 只对拥有重定向位图的窗口有效，对第三方窗口没用。
- **「幽灵窗口」原理**：程序未响应 5 秒后，USER32/DWM 会把窗口换成 `Ghost` 类的快照窗口并控制其 alpha。`DisableProcessWindowsGhosting` / `GhostWindowFromHungWindow` 这些 API 只是开关和查询，**没有设置 alpha 的入口**，所以无法复用，只能自己实现一份等价效果。
- **标题栏判定**（自绘标题栏的程序也能用）：
  1. DWM 标准标题栏高度（按 DPI 换算）
  2. 沿窗口顶边发 `WM_NCHITTEST`，问窗口「这个点算不算 HTCAPTION」（Chromium/Electron 系会如实回答）
  3. 窗口顶部落在客户区子窗口上时，按 44 逻辑像素兜底放宽
  最终判定带封顶 56 逻辑像素；全屏窗口不放宽。
- **触控板**：触控板一次滑动会产生几十个 `delta` 为 2~30 的小事件（真实滚轮一格是 120），所以累计满 120 才走一步。
- **坐标**：进程是 Per-Monitor V2 DPI 感知的，否则低层鼠标钩子给的物理像素会被 `WindowFromPoint` 按虚拟坐标解释，导致落错窗口。
- **任务栏**：Win11 22H2+ 的任务栏由 XAML 绘制，背景和图标在同一合成层——整窗 alpha 会把图标一起变淡，`SetWindowCompositionAttribute` 的 accent policy 和 `DWMWA_SYSTEMBACKDROP_TYPE` 在 XAML 任务栏上都被忽略，不注入 explorer 就改不了背景。所以 TransWin 只开关系统的「透明效果」（`EnableTransparency`，背景半透、图标不透明），不再给任务栏加分层 alpha；旧版留下的 `WS_EX_LAYERED` 启动时自动清掉。

## 已知限制

- 部分 UWP / `WS_EX_NOREDIRECTIONBITMAP` 窗口可能不吃 alpha（比如某些 Windows 终端实例、部分输入法候选窗）
- 以管理员身份运行的程序，需要 TransWin 也提权才能调
- 桌面（`Progman` / `WorkerW`）硬拦截，不会把壁纸调透明
- 任务栏透明只能开/关系统「透明效果」，不能按百分比调（Win11 XAML 任务栏限制，背景半透强度由系统固定）
- 个别触控板驱动会拦截 `Alt+滚轮` 组合，此时用键盘快捷键

## 从源码构建

只需要 .NET Framework 4.8 自带的 `csc.exe`（Windows 自带，无需安装任何东西）：

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

产物在 `dist\`（中文版）和 `dist-en\`（英文版）：`TransWin.exe`（内嵌图标和版本信息）、`WndDiag.exe`（窗口诊断工具）、`使用说明.txt`。
只构建其中一个：`build.ps1 -Lang zh` 或 `build.ps1 -Lang en`。英文版就是同一份源码加 `/define:EN` 编译出来的。

也可以手动编译：

```
csc /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ ^
    /out:TransWin.exe /win32icon:TransWin.ico ^
    /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll ^
    TransWin.cs AssemblyInfo.cs
```

## 目录结构

```
TransWin.cs        主程序（托盘、鼠标钩子、热键、透明度、任务栏、自启）
AssemblyInfo.cs    版本信息
TransWin.ico       图标（多尺寸，7 帧）
IcoGen.cs          图标生成器（纯代码绘制）
WndDiag.cs         窗口诊断工具源码
build.ps1          一键构建（默认同时产出中文版与英文版）
使用说明.txt        完整使用文档（中英双语）
```

界面文字都在 `TransWin.cs` 里的 `Loc.T(中文, English)` 中，`/define:EN` 时取英文。

## 测试环境

Windows 11 Pro 10.0.26300 / 2560×1600 @150% / .NET Framework 4.8

---

## English

[中文](#transwin) | **English**

Make any Windows window uniformly translucent so the wallpaper shows through — the same look as a hung "ghost" window, except you are in control.

**No blur.** This is not Mica/acrylic background tinting; it actually lowers the window's own opacity (`WS_EX_LAYERED` + `SetLayeredWindowAttributes`).

Single exe, no runtime to install, no admin rights needed, **Windows 10 1809+ / Windows 11**.

### Tiny footprint, tiny cost

A **~54 KB** exe: no installer, no bundled runtime, no background service. Double-click and it sits in the tray doing everything.

| Metric | Measured |
|---|---|
| Executable | **53.5 KB** (Chinese 54,784 bytes) / **54 KB** (English 55,296 bytes) |
| Release zip | **~50 KB** (exe + diagnostics tool + manual) |
| Install / dependencies | **None**. Portable single exe; no bundled runtime, reuses the built-in .NET Framework 4.8 |
| Private memory (resident) | **~28 MB** |
| Working set (incl. shared framework pages) | ~37 MB |
| Idle CPU | **0%** (0.000 s CPU over a 5 s sample) |
| Threads / handles | 4 threads / ~260 handles |
| Administrator rights | Not required |

Compared with Electron-based tools that ship 100+ MB installers, this one costs about as much memory as an image viewer while still delivering whole-window translucency, wheel/hotkey control, taskbar transparency and auto-start.

### Features

- **Wheel over the title bar** to change opacity: scroll up for clearer, down for more transparent
- **Works with custom-drawn title bars**: QQ, Docker, Chrome/Electron and similar apps
- **Touchpad aware**: dozens of tiny `delta` events from one swipe are accumulated into one step instead of slamming to the limit
- **Keyboard shortcuts**: `Alt+↑` / `Alt+↓` to adjust, `Ctrl+Alt+Shift+R` to reset to 100%, `Ctrl+Alt+Shift+T` to cycle presets
- **Taskbar transparency**: one-click toggle of Windows' own "Transparency effects" in the tray menu — translucent background, icons and text always stay opaque
- **Start with Windows**: one-click toggle in the tray menu, writes `HKCU\...\Run`, never touches system folders
- **Tray menu**: window diagnostics, taskbar transparency (system Transparency effects), auto-start, reset all
- **Single instance**, Per-Monitor V2 DPI aware, runs without elevation
- **~54 KB single exe, no install, zero dependencies, 0% idle CPU, ~28 MB resident**
- Documentation and UI are bilingual (Chinese / English)

### Quick start

1. Download the latest `TransWin-v*.zip` from [Releases](https://github.com/SWSP-Git/TransWin/releases) and extract it
2. Double-click `TransWin.exe` (no window appears; a small blue icon shows up in the tray)
3. Click the window you want to adjust and press `Alt+↓`, or hover its title bar and scroll

**Two language editions, released in parallel**: every release ships both `TransWin-vX.Y.Z-zh.zip` (Chinese UI) and `TransWin-vX.Y.Z-en.zip` (English UI). Same version number, identical features — only the interface language differs. Download whichever one you need.

Full manual: [使用说明.txt](使用说明.txt) (Chinese + English).

### Usage

#### Mouse

| Action | Effect |
|---|---|
| Wheel over the **title bar** | Scroll up = clearer, scroll down = more transparent |
| Wheel over the **taskbar** | Not handled; use the tray-menu toggle for taskbar transparency |

Scrolling inside window content is untouched; wheel events with the left/right mouse button held are not intercepted, so drag and selection keep working.

#### Keyboard (no mouse position needed)

| Key | Effect |
|---|---|
| `Alt + ↑` | More opaque (+15, about 6%) |
| `Alt + ↓` | More transparent (-15, down to 90% transparency = alpha 26) |
| `Ctrl + Alt + Shift + R` | Restore the current window to 100% |
| `Ctrl + Alt + Shift + T` | Cycle presets 100% / 86% / 75% / 63% / 51% |

If `Alt+↑/↓` is taken by another program, TransWin falls back to `Alt+Shift+↑/↓`, then `Ctrl+Alt+↑/↓`.
The active bindings are shown in the tray menu and in `%TEMP%\TransWin.status` (`up=` / `down=`).

> Note: once `Alt+↑` / `Alt+↓` are registered globally, Explorer's "go up one folder" shortcut stops working.

#### Tray menu

- **Diagnose current window**: tells you whether the window can be made translucent and why
- **Taskbar transparency (system Transparency effects)**: tick to enable / disable Windows' Transparency effects; icons stay opaque
- **Start with Windows (run at logon)**: tick to enable
- **Restore all windows to opaque**

#### Command line

```
TransWin.exe 0x00123456 180      set the given window's opacity (0-255) and exit
TransWin.exe --diag 0x00123456   diagnose a window
TransWin.exe --taskbar on|off|status  taskbar transparency (system Transparency effects): on / off / query
TransWin.exe --autostart on      enable auto-start (off / status)
```

`--taskbar status` / `--autostart status` exit code: 0 = enabled, 3 = disabled.

### How it works

- **Whole-window transparency**: add `WS_EX_LAYERED` to the window, then `SetLayeredWindowAttributes(hwnd, 0, alpha, LWA_ALPHA)`. This is the only public mechanism that can set whole-window alpha on **another process's** window. DWM's Mica/acrylic only tints what is *behind* the window and cannot change opaque content; `DWMWA_REDIRECTIONBITMAP_ALPHA` only works for windows that own a redirection bitmap.
- **Why the "ghost window" can't be reused**: after a window stops responding for 5 seconds, USER32/DWM swaps it with a snapshot window of class `Ghost` and controls its alpha itself. The only exported APIs are `DisableProcessWindowsGhosting` / `GhostWindowFromHungWindow` / `HungWindowFromGhostWindow` — switches and queries, **no way to set alpha** — so TransWin implements an equivalent effect itself.
- **Title bar detection** (for custom-drawn title bars):
  1. DWM standard caption height, scaled by DPI
  2. `WM_NCHITTEST` probes down the top edge asking "is this HTCAPTION?" (Chromium/Electron answer honestly)
  3. if the top strip is a child window inside the client area, fall back to 44 logical pixels
  Final band is capped at 56 logical pixels; full-screen windows get no relaxation.
- **Touchpad**: one swipe produces dozens of small `delta` events (2–30; a real mouse notch is 120), so TransWin accumulates to 120 before applying one step.
- **Coordinates**: the process is Per-Monitor V2 DPI aware, otherwise physical pixels from the low-level mouse hook would be misinterpreted as virtual coordinates by `WindowFromPoint`.
- **Taskbar**: on Windows 11 22H2+ the taskbar is drawn with XAML with its background and icons in the same composition layer — whole-window alpha fades the icons, and `SetWindowCompositionAttribute` accent policies and `DWMWA_SYSTEMBACKDROP_TYPE` are both ignored on the XAML taskbar, so the background can only be changed by injecting into explorer. TransWin therefore only toggles Windows' own "Transparency effects" (`EnableTransparency`: translucent background, opaque icons) and no longer applies layered alpha to the taskbar; any `WS_EX_LAYERED` left by older versions is removed at startup.

### Known limitations

- Some UWP / `WS_EX_NOREDIRECTIONBITMAP` windows may ignore alpha (e.g. some Windows Terminal instances, some IME candidate windows)
- Programs running as administrator require TransWin to be elevated too
- The desktop (`Progman` / `WorkerW`) is hard-blocked so the wallpaper never turns translucent
- Taskbar transparency can only toggle Windows' "Transparency effects"; it cannot be set per percentage (Windows 11 XAML taskbar limitation — the background translucency strength is fixed by Windows)
- A few touchpad drivers swallow the `Alt+wheel` combination; use the keyboard shortcuts instead

### Build from source

Only needs `csc.exe` from .NET Framework 4.8 (ships with Windows, nothing to install):

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

Output goes to `dist\` (Chinese edition) and `dist-en\` (English edition): `TransWin.exe` (icon + version info embedded), `WndDiag.exe` (window diagnostics), `使用说明.txt`.
Build only one: `build.ps1 -Lang zh` or `build.ps1 -Lang en`. The English edition is the same source compiled with `/define:EN`.

Manual build:

```
csc /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ ^
    /out:TransWin.exe /win32icon:TransWin.ico ^
    /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll ^
    TransWin.cs AssemblyInfo.cs
```

### Repository layout

```
TransWin.cs        main program (tray, mouse hook, hotkeys, opacity, taskbar, auto-start)
AssemblyInfo.cs    version info
TransWin.ico       icon (7 sizes)
IcoGen.cs          icon generator (drawn in code)
WndDiag.cs         window diagnostics tool source
build.ps1          one-command build (produces both Chinese and English editions by default)
使用说明.txt        full manual (Chinese + English)
```

All UI text lives in `Loc.T(Chinese, English)` inside `TransWin.cs`; compiling with `/define:EN` picks the English strings.

### Tested on

Windows 11 Pro 10.0.26300 / 2560×1600 @150% / .NET Framework 4.8

## License

[GPL-3.0](LICENSE) © 2026 SWSP-Git

本项目以 GNU General Public License v3.0 发布：可自由使用、修改和再分发，分发衍生作品时须同样以 GPL-3.0 开源并提供对应源代码。
