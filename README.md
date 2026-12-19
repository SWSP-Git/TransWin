# TransWin

把任意 Windows 窗口整窗调成半透明，直接透出后面的壁纸——就是程序卡死时那种「幽灵窗口」的观感，只是这次是你能随时开关的。

**不做模糊**，不是 Mica/亚克力那种给背景上色的效果，而是真把窗口本身的不透明度降下去（`WS_EX_LAYERED` + `SetLayeredWindowAttributes`）。

单文件 exe，不装运行时、不需要管理员权限，**Windows 10 1809+ / Windows 11**。

![icon](assets/icon.png)

## 功能

- **标题栏滚轮调透明度**：鼠标停在窗口标题栏上滚轮，上滚更清晰、下滚更透明
- **自绘标题栏也认**：QQ、Docker、Chrome/Electron 这类把标题栏画在客户区里的程序同样能调
- **触控板适配**：一次滑动产生的几十个小 `delta` 事件会累计成一格，不会一划冲到极限
- **键盘快捷键**：`Alt+↑` / `Alt+↓` 调透明度，`Ctrl+Alt+Shift+R` 恢复 100%，`Ctrl+Alt+Shift+T` 循环档位
- **任务栏透明**：任务栏（含副屏）也能调，滚轮 / 托盘菜单 / 命令行三选一，Explorer 重画后自动补回
- **开机自启**：托盘菜单一键开关，写 `HKCU\...\Run`，不碰系统目录
- **托盘菜单**：窗口诊断、任务栏透明度、开机自启、恢复全部
- **单实例**、Per-Monitor V2 DPI 感知、普通权限运行

## 快速开始

1. 到 [Releases](https://github.com/SWSP-Git/TransWin/releases) 下载最新的 `TransWin-v*.zip`，解压
2. 双击 `TransWin.exe`（不弹窗口，托盘里多一个蓝色小图标）
3. 点一下要调的窗口，按 `Alt+↓` 试试；或者把鼠标放到标题栏上滚轮

详细说明见 [使用说明.txt](使用说明.txt)。

## 用法

### 鼠标

| 操作 | 效果 |
|---|---|
| 光标停在**标题栏**上滚轮 | 上滚更清晰，下滚更透明 |
| 光标停在**任务栏**上滚轮 | 调整任务栏不透明度 |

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
- **任务栏透明度**：100% / 90% / 80% / 70% / 60% / 50%
- **开机自启（登录 Windows 时运行）**：勾选即开启
- **恢复全部窗口不透明**

### 命令行

```
TransWin.exe 0x00123456 180      设置指定窗口不透明度（0-255）后退出
TransWin.exe --diag 0x00123456   诊断窗口
TransWin.exe --taskbar 70        任务栏设成 70% 不透明
TransWin.exe --autostart on      开启开机自启（off / status）
```

`--autostart status` 退出码：0 = 已开启，3 = 未开启。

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
- **任务栏**：`Shell_TrayWnd` / `Shell_SecondaryTrayWnd` 有重定向位图，可以直接用同一条 alpha 路径；Explorer 重画清掉分层样式后由定时器自动补回。

## 已知限制

- 部分 UWP / `WS_EX_NOREDIRECTIONBITMAP` 窗口可能不吃 alpha（比如某些 Windows 终端实例、部分输入法候选窗）
- 以管理员身份运行的程序，需要 TransWin 也提权才能调
- 桌面（`Progman` / `WorkerW`）硬拦截，不会把壁纸调透明
- 个别触控板驱动会拦截 `Alt+滚轮` 组合，此时用键盘快捷键

## 从源码构建

只需要 .NET Framework 4.8 自带的 `csc.exe`（Windows 自带，无需安装任何东西）：

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

产物在 `dist\`：`TransWin.exe`（内嵌图标和版本信息）、`WndDiag.exe`（窗口诊断工具）、`使用说明.txt`。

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
build.ps1          一键构建
使用说明.txt        完整使用文档
```

## 测试环境

Windows 11 Pro 10.0.26300 / 2560×1600 @150% / .NET Framework 4.8

---

## English

**TransWin** makes any Windows window uniformly translucent (no blur) — the same look as a hung "ghost" window, but under your control.

- Hover a window's title bar and scroll to change opacity (works with custom-drawn title bars like QQ, Docker, Electron)
- `Alt+↑` / `Alt+↓` to adjust, `Ctrl+Alt+Shift+R` to reset, `Ctrl+Alt+Shift+T` to cycle presets
- Taskbar transparency, tray menu, optional auto-start
- Single exe, no installer, no admin rights, Windows 10 1809+ / Windows 11

Build with `build.ps1` (only needs the `csc.exe` shipped with .NET Framework 4.8).

## License

[MIT](LICENSE) © SWSP-Git
