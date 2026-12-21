// TransWin - 让任意窗口整体半透明（透出壁纸，不做模糊）
// Copyright (C) 2026 SWSP-Git
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.
//
// 编译: csc /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /out:TransWin.exe ^
//          /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll TransWin.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace TransWin
{
    /// 界面语言：同一份源码，编译时加 /define:EN 得到英文版，否则是中文版。
    /// 两个版本共用同一版本号、功能完全一致，平行发布。
    internal static class Loc
    {
#if EN
        public const bool En = true;
#else
        public const bool En = false;
#endif
        public static string T(string zh, string en)
        {
            return En ? en : zh;
        }
    }

    internal static class Nat
    {
        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_NOREDIRECTIONBITMAP = 0x00200000;

        public const uint LWA_COLORKEY = 0x1;
        public const uint LWA_ALPHA = 0x2;

        public const int WH_MOUSE_LL = 14;
        public const int WM_MOUSEWHEEL = 0x020A;
        public const int WM_HOTKEY = 0x0312;
        public const int WM_NCHITTEST = 0x0084;
        public const int HTCAPTION = 2;
        public const uint SMTO_ABORTIFHUNG = 0x0002;

        public const uint MOD_ALT = 0x1;
        public const uint MOD_CONTROL = 0x2;
        public const uint MOD_SHIFT = 0x4;

        public const int VK_MENU = 0x12;
        public const int VK_CONTROL = 0x11;

        public const uint GA_ROOT = 2;
        public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        public const int DWMWA_CLOAKED = 14;
        public const int SM_CYCAPTION = 4;
        public const int SM_CYSIZEFRAME = 32;
        public const int SM_CXPADDEDBORDER = 92;

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int X; public int Y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll", SetLastError = true)] public static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", SetLastError = true)] public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool GetLayeredWindowAttributes(IntPtr hWnd, out uint crKey, out byte bAlpha, out uint dwFlags);
        [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")] public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandle(string lpModuleName);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowTextLength(IntPtr hWnd);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
        [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(POINT p);
        [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool GetWindowRect(IntPtr hWnd, out RECT r);
        [DllImport("user32.dll")] public static extern int GetSystemMetrics(int nIndex);
        [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern uint GetDpiForSystem();
        [DllImport("user32.dll")] public static extern int GetSystemMetricsForDpi(int nIndex, uint dpi);
        [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr value);
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern bool BringWindowToTop(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int cmd);
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool attach);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
        [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr SendMessageTimeout(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromWindow(IntPtr hWnd, uint flags);
        [DllImport("user32.dll")] public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO info);
        [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr hWnd, int attr, out RECT value, int size);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttributeInt(IntPtr hWnd, int attr, out int value, int size);
        [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
        [DllImport("user32.dll")] public static extern IntPtr FindWindow(string className, string windowName);

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        /// 窗口可见边框（不含 Win10/11 拖拽边框的透明外扩），失败则退回 GetWindowRect
        public static bool TryGetFrameBounds(IntPtr h, out RECT r)
        {
            r = new RECT();
            try
            {
                if (DwmGetWindowAttribute(h, DWMWA_EXTENDED_FRAME_BOUNDS, out r, Marshal.SizeOf(typeof(RECT))) == 0
                    && r.Right > r.Left && r.Bottom > r.Top)
                    return true;
            }
            catch { }
            return GetWindowRect(h, out r);
        }

        /// 有效 DPI：老式 DPI 不感知的程序，其标题栏由 DWM 按系统 DPI 缩放，取两者较大值
        public static uint DpiOf(IntPtr h)
        {
            uint dpi = 96;
            try
            {
                uint win = GetDpiForWindow(h);
                uint sys = GetDpiForSystem();
                dpi = Math.Max(win, sys);
            }
            catch { }
            return dpi < 96 ? 96 : dpi;
        }

        /// 标准标题栏可视高度（含上边框，按窗口 DPI 换算）
        public static int CaptionBandHeight(IntPtr h)
        {
            uint dpi = DpiOf(h);
            int cap, frame, pad;
            try
            {
                cap = GetSystemMetricsForDpi(SM_CYCAPTION, dpi);
                frame = GetSystemMetricsForDpi(SM_CYSIZEFRAME, dpi);
                pad = GetSystemMetricsForDpi(SM_CXPADDEDBORDER, dpi);
            }
            catch (EntryPointNotFoundException)
            {
                double s = dpi / 96.0;
                cap = (int)(GetSystemMetrics(SM_CYCAPTION) * s);
                frame = (int)(GetSystemMetrics(SM_CYSIZEFRAME) * s);
                pad = (int)(GetSystemMetrics(SM_CXPADDEDBORDER) * s);
            }
            return cap + frame + pad;
        }
    }

    internal sealed class WinState
    {
        public uint OrigKey;
        public uint OrigFlags;
        public bool HadLayered;
        public byte Alpha = 255;
    }

    internal static class Opacity
    {
        // 循环预设：100% -> 86% -> 75% -> 63% -> 51% -> 回到 100%
        public static readonly byte[] Presets = { 255, 220, 190, 160, 130 };
        // 最透明只到 90%（不透明度 10%），防止窗口彻底看不见
        public const byte MinAlpha = 26;
        public const int WheelStep = 15;

        static readonly Dictionary<IntPtr, WinState> Map = new Dictionary<IntPtr, WinState>();

        public static WinState GetState(IntPtr h)
        {
            WinState s;
            if (Map.TryGetValue(h, out s))
                return s;

            s = new WinState();
            int ex = Nat.GetWindowLong(h, Nat.GWL_EXSTYLE);
            s.HadLayered = (ex & Nat.WS_EX_LAYERED) != 0;
            if (s.HadLayered)
            {
                uint key;
                byte a;
                uint flags;
                if (Nat.GetLayeredWindowAttributes(h, out key, out a, out flags))
                {
                    s.OrigKey = key;
                    s.OrigFlags = flags;
                    s.Alpha = a;
                }
            }
            Map[h] = s;
            return s;
        }

        /// 读窗口当前真实不透明度（缓存可能因外部改写、Explorer 重建而漂移）
        public static byte GetAlpha(IntPtr h)
        {
            if (h == IntPtr.Zero || !Nat.IsWindow(h))
                return 255;

            int ex = Nat.GetWindowLong(h, Nat.GWL_EXSTYLE);
            if ((ex & Nat.WS_EX_LAYERED) == 0)
                return 255;   // 还是完全不透明状态

            uint key;
            byte a;
            uint flags;
            if (Nat.GetLayeredWindowAttributes(h, out key, out a, out flags))
            {
                GetState(h).Alpha = a;   // 顺手纠正缓存
                return a;
            }
            return GetState(h).Alpha;
        }

        public static bool Apply(IntPtr h, byte alpha)
        {
            if (h == IntPtr.Zero || !Nat.IsWindow(h))
                return false;

            WinState s = GetState(h);
            int ex = Nat.GetWindowLong(h, Nat.GWL_EXSTYLE);
            if ((ex & Nat.WS_EX_LAYERED) == 0)
                Nat.SetWindowLong(h, Nat.GWL_EXSTYLE, ex | Nat.WS_EX_LAYERED);

            uint flags = Nat.LWA_ALPHA | (s.OrigFlags & Nat.LWA_COLORKEY);
            if (!Nat.SetLayeredWindowAttributes(h, s.OrigKey, alpha, flags))
                return false;

            s.Alpha = alpha;
            return true;
        }

        public static byte Cycle(IntPtr h, out bool ok)
        {
            byte cur = GetAlpha(h);
            int idx = Array.IndexOf(Presets, cur);
            byte next;
            if (idx < 0)
                next = (cur > Presets[1]) ? Presets[1] : Presets[Presets.Length - 1];
            else
                next = Presets[(idx + 1) % Presets.Length];

            ok = Apply(h, next);
            return next;
        }

        public static byte Step(IntPtr h, int delta, out bool ok)
        {
            int a = GetAlpha(h) + delta;
            if (a > 255) a = 255;
            if (a < MinAlpha) a = MinAlpha;
            byte v = (byte)a;
            ok = Apply(h, v);
            return v;
        }

        public static int ResetAll()
        {
            int n = 0;
            foreach (IntPtr h in new List<IntPtr>(Map.Keys))
            {
                if (!Nat.IsWindow(h))
                    continue;
                if (Apply(h, 255))
                    n++;
            }
            return n;
        }
    }

    internal sealed class KeySpec
    {
        public readonly uint Mods;
        public readonly uint Vk;
        public readonly string Text;

        public KeySpec(uint mods, uint vk, string text)
        {
            Mods = mods;
            Vk = vk;
            Text = text;
        }
    }

    /// 单窗口诊断：这个窗口到底能不能被做成半透明，为什么
    internal static class Diag
    {
        public static string Run(IntPtr h)
        {
            if (!Nat.IsWindow(h))
                return Loc.T("没有取到窗口句柄。", "No window handle.");

            StringBuilder sb = new StringBuilder();
            int ex = Nat.GetWindowLong(h, Nat.GWL_EXSTYLE);
            int cloaked = 0;
            try { Nat.DwmGetWindowAttributeInt(h, Nat.DWMWA_CLOAKED, out cloaked, 4); } catch { }

            sb.AppendLine(Loc.T("窗口：", "Window: ") + SafeTitle(h));
            sb.AppendLine(Loc.T("类名：", "Class: ") + SafeClass(h));
            sb.AppendLine(Loc.T("扩展样式：", "Extended style: ") + "0x" + ex.ToString("x8") + "  " + FlagsText(ex));
            if (cloaked != 0)
                sb.AppendLine(Loc.T("状态：DWM 已 cloaked（其他虚拟桌面隐藏中），可能测不出来",
                    "Status: cloaked by DWM (hidden on another virtual desktop); may not be measurable"));

            // 1) 能否挂上分层样式
            if ((ex & Nat.WS_EX_LAYERED) == 0)
            {
                int prev = Nat.SetWindowLong(h, Nat.GWL_EXSTYLE, ex | Nat.WS_EX_LAYERED);
                int err = Marshal.GetLastWin32Error();
                if (prev == 0 && err != 0)
                {
                    Nat.SetWindowLong(h, Nat.GWL_EXSTYLE, ex);
                    sb.AppendLine(Loc.T("挂 WS_EX_LAYERED：失败，错误码 ", "Adding WS_EX_LAYERED failed, error ") + err +
                        (err == 5 ? Loc.T("（拒绝访问：目标程序完整性更高，通常是管理员权限程序）",
                                          " (access denied: the target runs at higher integrity, usually elevated)") : ""));
                    sb.AppendLine();
                    sb.AppendLine(Loc.T("结论：改不了这个窗口，需要以管理员身份运行本工具。",
                        "Conclusion: cannot change this window; run TransWin as administrator."));
                    return sb.ToString();
                }
            }

            Nat.RECT frame;
            if (!Nat.TryGetFrameBounds(h, out frame))
            {
                sb.AppendLine(Loc.T("取窗口矩形失败。", "Failed to get the window rectangle."));
                return sb.ToString();
            }
            sb.AppendLine(Loc.T("标题栏判定带：", "Caption band: ") + Program.BandForDiag(h, frame) +
                Loc.T(" 物理像素（DPI ", " physical px (DPI ") + Nat.DpiOf(h) + ")");

            // 截图必须拍到真实画面，目标不在前台就先提上来
            if (Nat.GetForegroundWindow() != h)
            {
                ForceForeground(h);
                System.Threading.Thread.Sleep(450);
            }

            // 2) 基线：不改动连拍两张
            Bitmap b1 = Grab(frame);
            System.Threading.Thread.Sleep(320);
            Bitmap b2 = Grab(frame);
            if (b1 == null || b2 == null)
            {
                sb.AppendLine(Loc.T("截图失败。", "Screenshot failed."));
                return sb.ToString();
            }
            double baseDiff = MeanDiff(b1, b2);
            b1.Dispose();

            // 3) 压到 60/255 再拍一张
            byte keepAlpha = 255;
            uint keepKey = 0;
            uint keepFlags = Nat.LWA_ALPHA;
            if ((ex & Nat.WS_EX_LAYERED) != 0)
                Nat.GetLayeredWindowAttributes(h, out keepKey, out keepAlpha, out keepFlags);

            bool ok = Nat.SetLayeredWindowAttributes(h, keepKey, 60, Nat.LWA_ALPHA);
            int setErr = Marshal.GetLastWin32Error();
            System.Threading.Thread.Sleep(450);
            Bitmap b3 = Grab(frame);

            // 4) 还原
            Nat.SetLayeredWindowAttributes(h, keepKey, keepAlpha, keepFlags);
            if ((ex & Nat.WS_EX_LAYERED) == 0)
                Nat.SetWindowLong(h, Nat.GWL_EXSTYLE, ex);
            System.Threading.Thread.Sleep(200);

            if (!ok)
            {
                b2.Dispose();
                if (b3 != null) b3.Dispose();
                sb.AppendLine(Loc.T("SetLayeredWindowAttributes：失败，错误码 ", "SetLayeredWindowAttributes failed, error ") + setErr +
                    (setErr == 5 ? Loc.T("（拒绝访问）", " (access denied)") : ""));
                sb.AppendLine();
                sb.AppendLine(Loc.T("结论：改不了这个窗口。", "Conclusion: cannot change this window."));
                return sb.ToString();
            }
            if (b3 == null)
            {
                b2.Dispose();
                sb.AppendLine(Loc.T("第二张截图失败。", "Second screenshot failed."));
                return sb.ToString();
            }

            double effect = MeanDiff(b2, b3);
            b2.Dispose();
            b3.Dispose();

            sb.AppendLine(Loc.T("基线差异（不改动时的画面抖动）：", "Baseline difference (jitter without changes): ") + baseDiff.ToString("F2"));
            sb.AppendLine(Loc.T("效果差异（alpha 降到 24% 后）：", "Effect difference (alpha lowered to 24%): ") + effect.ToString("F2"));
            sb.AppendLine();
            if (effect > baseDiff * 2.0 + 3.0)
            {
                sb.AppendLine(Loc.T("结论：这个窗口【可以】被调成半透明。", "Conclusion: this window CAN be made translucent."));
                sb.AppendLine(Loc.T("若滚轮仍没反应，就是标题栏判定没命中，请提供窗口类名以便调整判定带。",
                    "If the wheel still does nothing, the title-bar hit test missed; report the window class to tune the band."));
            }
            else
            {
                sb.AppendLine(Loc.T("结论：API 返回成功但画面没变，这个窗口【不接受】整窗 alpha。",
                    "Conclusion: the API succeeded but the picture did not change; this window does NOT accept whole-window alpha."));
                sb.AppendLine(Loc.T("典型原因：内容由 DirectComposition 直接提交给 DWM，没有重定向位图。",
                    "Typical cause: content is submitted to DWM via DirectComposition with no redirection bitmap."));
            }
            return sb.ToString();
        }

        static Bitmap Grab(Nat.RECT r)
        {
            int w = r.Right - r.Left;
            int hh = r.Bottom - r.Top;
            if (w <= 0 || hh <= 0 || w > 8000 || hh > 8000)
                return null;
            try
            {
                Bitmap bmp = new Bitmap(w, hh);
                using (Graphics g = Graphics.FromImage(bmp))
                    g.CopyFromScreen(r.Left, r.Top, 0, 0, new Size(w, hh));
                return bmp;
            }
            catch { return null; }
        }

        static double MeanDiff(Bitmap a, Bitmap b)
        {
            int w = Math.Min(a.Width, b.Width);
            int hh = Math.Min(a.Height, b.Height);
            long sum = 0;
            long n = 0;
            for (int y = 0; y < hh; y += 4)
            {
                for (int x = 0; x < w; x += 4)
                {
                    Color ca = a.GetPixel(x, y);
                    Color cb = b.GetPixel(x, y);
                    sum += Math.Abs(ca.R - cb.R) + Math.Abs(ca.G - cb.G) + Math.Abs(ca.B - cb.B);
                    n += 3;
                }
            }
            return n == 0 ? 0 : (double)sum / n;
        }

        static string SafeTitle(IntPtr h)
        {
            int len = Nat.GetWindowTextLength(h);
            if (len <= 0)
                return Loc.T("(无标题)", "(untitled)");
            StringBuilder sb = new StringBuilder(len + 1);
            Nat.GetWindowText(h, sb, sb.Capacity);
            return sb.ToString();
        }

        static string SafeClass(IntPtr h)
        {
            StringBuilder sb = new StringBuilder(256);
            Nat.GetClassName(h, sb, sb.Capacity);
            return sb.ToString();
        }

        static string FlagsText(int ex)
        {
            StringBuilder sb = new StringBuilder();
            if ((ex & Nat.WS_EX_LAYERED) != 0) sb.Append("LAYERED ");
            if ((ex & Nat.WS_EX_NOREDIRECTIONBITMAP) != 0) sb.Append("NOREDIRECTIONBITMAP ");
            if ((ex & Nat.WS_EX_TRANSPARENT) != 0) sb.Append("TRANSPARENT ");
            if ((ex & 0x02000000) != 0) sb.Append("COMPOSITED ");
            return sb.ToString().Trim();
        }

        internal static void ForceForeground(IntPtr h)
        {
            IntPtr fg = Nat.GetForegroundWindow();
            uint tidFg = 0;
            Nat.GetWindowThreadProcessId(fg, out tidFg);
            uint me = Nat.GetCurrentThreadId();
            Nat.AttachThreadInput(me, tidFg, true);
            Nat.ShowWindow(h, 9);
            Nat.BringWindowToTop(h);
            Nat.SetForegroundWindow(h);
            Nat.AttachThreadInput(me, tidFg, false);
        }

        /// 任务栏/托盘菜单等 shell 窗口不算"用户想操作的目标"
        internal static bool IsShellWindow(IntPtr h)
        {
            string cls = SafeClass(h);
            return cls == "Shell_TrayWnd"
                || cls == "Shell_SecondaryTrayWnd"
                || cls == "NotifyIconOverflowWindow"
                || cls == "TopLevelWindowForOverflowXamlIsland"
                || cls == "#32768";
        }
    }

    internal sealed class MessageWindow : NativeWindow
    {
        public MessageWindow()
        {
            CreateHandle(new CreateParams());
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Nat.WM_HOTKEY)
                Program.OnHotkey(m.WParam.ToInt32());
            base.WndProc(ref m);
        }
    }

    internal static class Program
    {
        const int HK_CYCLE = 1001;
        const int HK_RESET = 1002;
        const int HK_UP = 1003;
        const int HK_DOWN = 1004;
        const uint CTRL_ALT = Nat.MOD_CONTROL | Nat.MOD_ALT;
        const uint CTRL_ALT_SHIFT = Nat.MOD_CONTROL | Nat.MOD_ALT | Nat.MOD_SHIFT;

        static NotifyIcon tray;
        static MessageWindow msgWin;
        static System.Threading.Mutex single;
        static Nat.HookProc mouseProc;
        static IntPtr mouseHook = IntPtr.Zero;
        static IntPtr lastForeground = IntPtr.Zero;
        static Timer fgTimer;
        static Timer hookTimer;
        static string cycleKey = null;
        static string resetKey = null;
        static string upKey = null;
        static string downKey = null;

        static readonly bool DebugLog = Environment.GetEnvironmentVariable("TRANS_DEBUG") == "1";

        static readonly KeySpec[] CycleCandidates =
        {
            new KeySpec(CTRL_ALT, (uint)'T', "Ctrl+Alt+T"),
            new KeySpec(CTRL_ALT_SHIFT, (uint)'T', "Ctrl+Alt+Shift+T"),
            new KeySpec(CTRL_ALT, (uint)'F', "Ctrl+Alt+F"),
            new KeySpec(CTRL_ALT_SHIFT, (uint)'F', "Ctrl+Alt+Shift+F"),
            new KeySpec(CTRL_ALT, (uint)'G', "Ctrl+Alt+G")
        };

        static readonly KeySpec[] ResetCandidates =
        {
            new KeySpec(CTRL_ALT, (uint)'R', "Ctrl+Alt+R"),
            new KeySpec(CTRL_ALT_SHIFT, (uint)'R', "Ctrl+Alt+Shift+R"),
            new KeySpec(CTRL_ALT, (uint)'H', "Ctrl+Alt+H")
        };

        // 不依赖鼠标位置的兜底通道：触控板/钩子被拦时照样能用
        // 首选 Alt+↑/↓；若被占用则退到 Alt+Shift+↑/↓，再退 Ctrl+Alt+↑/↓
        static readonly KeySpec[] UpCandidates =
        {
            new KeySpec(Nat.MOD_ALT, 0x26, "Alt+↑"),
            new KeySpec(Nat.MOD_ALT | Nat.MOD_SHIFT, 0x26, "Alt+Shift+↑"),
            new KeySpec(CTRL_ALT, 0x26, "Ctrl+Alt+↑")
        };

        static readonly KeySpec[] DownCandidates =
        {
            new KeySpec(Nat.MOD_ALT, 0x28, "Alt+↓"),
            new KeySpec(Nat.MOD_ALT | Nat.MOD_SHIFT, 0x28, "Alt+Shift+↓"),
            new KeySpec(CTRL_ALT, 0x28, "Ctrl+Alt+↓")
        };

        [STAThread]
        static int Main(string[] args)
        {
            // 必须在任何窗口/钩子之前声明，保证全流程使用物理像素坐标
            EnableDpiAwareness();
            try
            {
                return Run(args);
            }
            catch (Exception ex)
            {
                try
                {
                    File.AppendAllText(Path.Combine(Path.GetTempPath(), "TransWin.log"),
                        DateTime.Now.ToString("s", CultureInfo.InvariantCulture) + "  " + ex + Environment.NewLine);
                }
                catch { }
                return 3;
            }
        }

        static int Run(string[] args)
        {
            // 诊断模式: TransWin.exe --diag 0x00123456
            if (args.Length >= 2 && args[0] == "--diag")
            {
                IntPtr dh;
                if (!TryParseHwnd(args[1], out dh))
                    return 2;
                try { Console.OutputEncoding = new UTF8Encoding(false); } catch { }
                Console.Out.Write(Diag.Run(dh));
                Console.Out.Flush();
                return 0;
            }

            // 开机自启开关: TransWin.exe --autostart on|off|status
            if (args.Length >= 2 && args[0] == "--autostart")
            {
                string mode = args[1].ToLowerInvariant();
                if (mode == "on")
                    return SetAutoStart(true) ? 0 : 1;
                if (mode == "off")
                    return SetAutoStart(false) ? 0 : 1;
                if (mode == "status")
                    return IsAutoStartEnabled() ? 0 : 3;
                return 2;
            }

            // 任务栏透明（系统「透明效果」开关）: TransWin.exe --taskbar on|off|status
            if (args.Length >= 2 && args[0] == "--taskbar")
            {
                string mode = args[1].ToLowerInvariant();
                if (mode == "on")
                    return SetTaskbarTransparency(true) ? 0 : 1;
                if (mode == "off")
                    return SetTaskbarTransparency(false) ? 0 : 1;
                if (mode == "status")
                    return IsTaskbarTransparencyEnabled() ? 0 : 3;
                return 2;
            }

            // 命令行模式: TransWin.exe 0x00123456 180 -> 设置透明度后立即退出
            if (args.Length >= 2)
            {
                IntPtr h;
                int a;
                if (TryParseHwnd(args[0], out h) && int.TryParse(args[1], out a))
                {
                    if (a < 0) a = 0;
                    if (a > 255) a = 255;
                    return Opacity.Apply(h, (byte)a) ? 0 : 1;
                }
                return 2;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 单实例：重复启动直接退出，避免多个托盘图标抢钩子
            bool createdNew;
            single = new System.Threading.Mutex(true, "TransWin.SingleInstance.7A1F3C", out createdNew);
            if (!createdNew)
                return 0;

            // 旧版本用整窗 alpha 调过任务栏（图标也会跟着变淡），升级后清掉遗留的分层样式
            try { File.Delete(Path.Combine(Path.GetTempPath(), "TransWin.taskbar")); } catch { }
            CleanupLegacyTaskbar();

            msgWin = new MessageWindow();
            cycleKey = BindFirst(HK_CYCLE, CycleCandidates);
            resetKey = BindFirst(HK_RESET, ResetCandidates);
            upKey = BindFirst(HK_UP, UpCandidates);
            downKey = BindFirst(HK_DOWN, DownCandidates);

            mouseProc = MouseHookProc;
            mouseHook = Nat.SetWindowsHookEx(Nat.WH_MOUSE_LL, mouseProc, Nat.GetModuleHandle(null), 0);

            WriteStatus();
            BuildTray();

            fgTimer = new Timer();
            fgTimer.Interval = 500;
            fgTimer.Tick += TrackForeground;
            fgTimer.Start();

            // 低级鼠标钩子可能被系统因超时静默摘掉（或被安全软件摘掉），定期重装让它自愈；
            // 同时把"收到多少滚轮、处理了多少"写进 status，方便排查"到底有没有收到事件"
            hookTimer = new Timer();
            hookTimer.Interval = 5000;
            hookTimer.Tick += delegate
            {
                tickCount++;
                DumpWheels();
                CleanupLegacyTaskbar();
                if (wheelSeen != lastStatusSeen)
                {
                    WriteStatus();
                    lastStatusSeen = wheelSeen;
                }
                if (tickCount % 6 == 0)
                    ReinstallHook();
            };
            hookTimer.Start();

            SetStatus(Loc.T("TransWin · " + (cycleKey != null ? cycleKey : "滚轮") + " 调透明度",
                            "TransWin · " + (cycleKey != null ? cycleKey : "wheel") + " adjusts opacity"));

            Application.Run(new ApplicationContext());

            if (mouseHook != IntPtr.Zero)
                Nat.UnhookWindowsHookEx(mouseHook);
            Nat.UnregisterHotKey(msgWin.Handle, HK_CYCLE);
            Nat.UnregisterHotKey(msgWin.Handle, HK_RESET);
            if (tray != null)
            {
                tray.Visible = false;
                tray.Dispose();
            }
            return 0;
        }

        static void EnableDpiAwareness()
        {
            try
            {
                if (Nat.SetProcessDpiAwarenessContext(new IntPtr(-4)))   // PER_MONITOR_AWARE_V2
                    return;
            }
            catch { }
            try
            {
                if (Nat.SetProcessDpiAwarenessContext(new IntPtr(-3)))   // PER_MONITOR_AWARE
                    return;
            }
            catch { }
            try { Nat.SetProcessDPIAware(); }
            catch { }
        }

        static void WriteStatus()
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "TransWin.status");
                File.WriteAllText(path,
                    "pid=" + System.Diagnostics.Process.GetCurrentProcess().Id + Environment.NewLine +
                    "cycle=" + (cycleKey ?? "(none)") + Environment.NewLine +
                    "reset=" + (resetKey ?? "(none)") + Environment.NewLine +
                    "up=" + (upKey ?? "(none)") + Environment.NewLine +
                    "down=" + (downKey ?? "(none)") + Environment.NewLine +
                    "wheel_hook=" + (mouseHook != IntPtr.Zero ? "ok" : "failed") + Environment.NewLine +
                    "screen=" + Nat.GetSystemMetrics(0) + "x" + Nat.GetSystemMetrics(1) + Environment.NewLine +
                    "hook_reinstalls=" + hookReinstalls + Environment.NewLine +
                    "wheels_seen=" + wheelSeen + Environment.NewLine +
                    "wheels_handled=" + wheelHandled + Environment.NewLine +
                    "started=" + startedAt + Environment.NewLine +
                    "updated=" + DateTime.Now.ToString("s", CultureInfo.InvariantCulture) + Environment.NewLine,
                    Encoding.UTF8);
            }
            catch { }
        }

        static string startedAt = DateTime.Now.ToString("s", CultureInfo.InvariantCulture);
        static int hookReinstalls;
        static long wheelHandled;
        static int tickCount;
        static int lastStatusSeen;

        static void ReinstallHook()
        {
            try
            {
                if (mouseHook != IntPtr.Zero)
                    Nat.UnhookWindowsHookEx(mouseHook);
                mouseHook = Nat.SetWindowsHookEx(Nat.WH_MOUSE_LL, mouseProc, Nat.GetModuleHandle(null), 0);
                hookReinstalls++;
                if (mouseHook == IntPtr.Zero)
                    Dbg("hook reinstall FAILED, err=" + Marshal.GetLastWin32Error());
            }
            catch (Exception ex)
            {
                Dbg("hook reinstall exception: " + ex.Message);
            }
        }

        static string BindFirst(int id, KeySpec[] specs)
        {
            foreach (KeySpec s in specs)
            {
                if (Nat.RegisterHotKey(msgWin.Handle, id, s.Mods, s.Vk))
                    return s.Text;
            }
            return null;
        }

        static bool TryParseHwnd(string s, out IntPtr h)
        {
            h = IntPtr.Zero;
            s = (s ?? "").Trim();
            long v;
            bool ok;
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                ok = long.TryParse(s.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v);
            else
                ok = long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v);
            if (!ok)
                return false;
            h = new IntPtr(v);
            return Nat.IsWindow(h);
        }

        static Icon MakeIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (SolidBrush body = new SolidBrush(Color.FromArgb(150, 30, 144, 255)))
                using (Pen edge = new Pen(Color.FromArgb(230, 255, 255, 255), 2f))
                {
                    g.FillRectangle(body, 3, 6, 26, 20);
                    g.DrawRectangle(edge, 4, 7, 24, 18);
                }
                IntPtr h = bmp.GetHicon();
                return Icon.FromHandle(h);
            }
        }

        static void BuildTray()
        {
            tray = new NotifyIcon();
            tray.Icon = MakeIcon();
            tray.Text = "TransWin";
            tray.Visible = true;

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Loc.T("使用说明 / 已生效快捷键", "Help / active hotkeys"), null, delegate { ShowHelp(); });
            menu.Items.Add(Loc.T("诊断当前窗口（能不能变半透明）", "Diagnose window (can it be translucent?)"), null, delegate
            {
                IntPtr fg = CurrentTarget();
                string report;
                try
                {
                    report = Diag.Run(fg);
                }
                catch (Exception ex)
                {
                    report = Loc.T("诊断异常：", "Diagnostics failed: ") + ex.Message;
                }
                MessageBox.Show(report, Loc.T("TransWin 诊断", "TransWin diagnostics"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            menu.Items.Add(Loc.T("记录滚轮日志（30 秒，排查用）", "Log wheel events (30 s, for troubleshooting)"), null, delegate { StartWheelLog(); });

            taskbarTransItem = new ToolStripMenuItem(Loc.T("任务栏透明（系统透明效果）", "Taskbar transparency (system Transparency effects)"));
            taskbarTransItem.Click += delegate
            {
                bool want = !IsTaskbarTransparencyEnabled();
                if (SetTaskbarTransparency(want))
                {
                    taskbarTransItem.Checked = want;
                    SetStatus(Loc.T("TransWin · 任务栏透明（系统透明效果）已" + (want ? "开启" : "关闭"),
                                    "TransWin · taskbar transparency (system Transparency effects) " + (want ? "on" : "off")));
                    LogAction("taskbar transparency -> " + (want ? "on" : "off"));
                }
                else
                {
                    MessageBox.Show(Loc.T("写入注册表失败，可能被安全软件拦截：\n",
                                          "Failed to write the registry (possibly blocked by security software):\n") + PersonalizeKeyPath,
                        "TransWin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            menu.Items.Add(taskbarTransItem);

            autoStartItem = new ToolStripMenuItem(Loc.T("开机自启（登录时运行）", "Start with Windows (at logon)"));
            autoStartItem.Click += delegate
            {
                bool want = !IsAutoStartEnabled();
                if (SetAutoStart(want))
                {
                    autoStartItem.Checked = want;
                    SetStatus(Loc.T("TransWin · 开机自启已" + (want ? "开启" : "关闭"),
                                    "TransWin · auto-start " + (want ? "enabled" : "disabled")));
                    LogAction("autostart -> " + (want ? "on" : "off") + " path=" + Application.ExecutablePath);
                }
                else
                {
                    MessageBox.Show(Loc.T("写入注册表失败，可能被安全软件拦截：\n",
                                          "Failed to write the registry (possibly blocked by security software):\n") + RunKeyPath,
                        "TransWin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            menu.Items.Add(autoStartItem);
            menu.Opening += delegate
            {
                if (autoStartItem != null) autoStartItem.Checked = IsAutoStartEnabled();
                if (taskbarTransItem != null) taskbarTransItem.Checked = IsTaskbarTransparencyEnabled();
            };

            menu.Items.Add(Loc.T("恢复全部窗口不透明", "Restore all windows to opaque"), null, delegate
            {
                int n = Opacity.ResetAll();
                SetStatus(Loc.T("TransWin · 已恢复 " + n + " 个窗口", "TransWin · restored " + n + " windows"));
            });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Loc.T("退出", "Exit"), null, delegate { Application.Exit(); });
            tray.ContextMenuStrip = menu;
            tray.DoubleClick += delegate { ShowHelp(); };
        }

        static void ShowHelp()
        {
            string zh =
                "调透明度（键盘，最稳）：\n" +
                "  更透明   " + (downKey != null ? downKey : "（未绑定）") + "\n" +
                "  更清晰   " + (upKey != null ? upKey : "（未绑定）") + "\n" +
                "  恢复100% " + (resetKey != null ? resetKey : "（未绑定）") + "\n" +
                "  循环档位 " + (cycleKey != null ? cycleKey : "（未绑定）") + "\n\n" +
                "鼠标滚轮：\n" +
                "  光标停在窗口标题栏上滚：上滚更清晰、下滚更透明，最透明到 90%。\n" +
                "  任意位置可用 Alt+滚轮 / Ctrl+Alt+滚轮。\n\n" +
                "任务栏透明：托盘菜单 -> 任务栏透明（系统透明效果）开关，图标始终保持不透明。\n\n" +
                "注意：Alt+↑ / Alt+↓ 被全局占用后，资源管理器的「上一级」快捷键会失效。\n" +
                "调不动时：右键托盘 -> 记录滚轮日志（30 秒）/ 诊断当前窗口。";
            string en =
                "Adjust opacity (keyboard, most reliable):\n" +
                "  more transparent   " + (downKey != null ? downKey : "(unbound)") + "\n" +
                "  more opaque        " + (upKey != null ? upKey : "(unbound)") + "\n" +
                "  restore 100%       " + (resetKey != null ? resetKey : "(unbound)") + "\n" +
                "  cycle presets      " + (cycleKey != null ? cycleKey : "(unbound)") + "\n\n" +
                "Mouse wheel:\n" +
                "  Hover a window title bar and scroll: up = clearer, down = more transparent (max 90% transparent).\n" +
                "  Alt+wheel or Ctrl+Alt+wheel works anywhere in a window.\n\n" +
                "Taskbar transparency: tray menu -> Taskbar transparency (system Transparency effects); icons always stay opaque.\n\n" +
                "Note: once Alt+Up / Alt+Down are registered globally, Explorer's \"go up one folder\" shortcut stops working.\n" +
                "If nothing happens: right-click tray -> Log wheel events (30 s) / Diagnose window.";
            MessageBox.Show(Loc.T(zh, en), "TransWin", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- 开机自启（HKCU\...\Run，只影响当前用户，不需要管理员） ----------
        const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string RunValueName = "TransWin";
        static ToolStripMenuItem autoStartItem;
        static ToolStripMenuItem taskbarTransItem;

        // ---------- 任务栏透明：只切 Windows 自己的「透明效果」 ----------
        // Win11 22H2+ 的任务栏是 XAML 画的（背景和图标同一合成层），窗口级 alpha 会把图标一起变淡，
        // SetWindowCompositionAttribute 的 accent policy 也被忽略；不注入 explorer 就改不了背景。
        // 所以这里只开关系统的「透明效果」（设置 -> 个性化 -> 颜色 -> 透明效果），背景半透、图标始终 100%。
        const string PersonalizeKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
        const string TransparencyValueName = "EnableTransparency";

        internal static bool IsTaskbarTransparencyEnabled()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(PersonalizeKeyPath, false))
                {
                    if (k == null)
                        return true;
                    object v = k.GetValue(TransparencyValueName);
                    if (v is int)
                        return (int)v != 0;
                    return true;
                }
            }
            catch
            {
                return true;
            }
        }

        internal static bool SetTaskbarTransparency(bool on)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(PersonalizeKeyPath, true))
                {
                    if (k == null)
                        return false;
                    k.SetValue(TransparencyValueName, on ? 1 : 0, RegistryValueKind.DWord);
                }
            }
            catch
            {
                return false;
            }
            // 通知 Explorer / DWM 立即生效
            try
            {
                IntPtr res;
                IntPtr str = Marshal.StringToHGlobalUni("ImmersiveColorSet");
                try
                {
                    Nat.SendMessageTimeout(new IntPtr(0xFFFF), 0x001A, IntPtr.Zero, str, Nat.SMTO_ABORTIFHUNG, 2000, out res);
                }
                finally { Marshal.FreeHGlobal(str); }
            }
            catch { }
            return true;
        }

        static string AutoStartCommand()
        {
            return "\"" + Application.ExecutablePath + "\"";
        }

        internal static bool IsAutoStartEnabled()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (k == null)
                        return false;
                    string v = k.GetValue(RunValueName) as string;
                    if (string.IsNullOrEmpty(v))
                        return false;
                    // 路径被改过（比如换了目录）也算"未正确开启"
                    return v.Trim().Trim('"').Equals(Application.ExecutablePath,
                        StringComparison.OrdinalIgnoreCase);
                }
            }
            catch
            {
                return false;
            }
        }

        internal static bool SetAutoStart(bool on)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (k == null)
                        return false;
                    if (on)
                        k.SetValue(RunValueName, AutoStartCommand(), RegistryValueKind.String);
                    else if (k.GetValue(RunValueName) != null)
                        k.DeleteValue(RunValueName, false);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        static void SetStatus(string text)
        {
            if (tray != null)
                tray.Text = text.Length > 63 ? text.Substring(0, 63) : text;
        }

        /// 点托盘菜单时前台会变成任务栏/菜单，所以要用定时记下的"上一个真实窗口"
        static IntPtr CurrentTarget()
        {
            IntPtr fg = Nat.GetForegroundWindow();
            if (fg != IntPtr.Zero && fg != msgWin.Handle && !Diag.IsShellWindow(fg))
                return fg;
            return lastForeground != IntPtr.Zero ? lastForeground : fg;
        }

        static void TrackForeground(object sender, EventArgs e)
        {
            IntPtr h = Nat.GetForegroundWindow();
            if (h == IntPtr.Zero || h == msgWin.Handle)
                return;
            if (Diag.IsShellWindow(h))
                return;
            lastForeground = h;
        }

        static string Describe(IntPtr h, byte alpha)
        {
            int pct = (int)Math.Round(alpha * 100.0 / 255.0);
            string title = "";
            int len = Nat.GetWindowTextLength(h);
            if (len > 0)
            {
                StringBuilder sb = new StringBuilder(len + 1);
                Nat.GetWindowText(h, sb, sb.Capacity);
                title = sb.ToString();
            }
            if (title.Length > 28)
                title = title.Substring(0, 28) + "…";
            return "TransWin · " + pct + "%" + (title.Length > 0 ? " · " + title : "");
        }

        public static void OnHotkey(int id)
        {
            IntPtr h = Nat.GetForegroundWindow();

            // 桌面/任务栏不调：桌面会把壁纸弄透明，任务栏整窗 alpha 会把图标一起变淡
            if (IsShellOrDesktop(h) || IsTaskbar(h))
            {
                LogAction("hotkey id=" + id + " -> shell/desktop skipped tgt=0x" + h.ToInt64().ToString("x") +
                    "(" + ClassOf(h) + ")");
                SetStatus(Loc.T("TransWin · 桌面/任务栏不参与调透明", "TransWin · desktop/taskbar are not adjustable"));
                return;
            }

            if (id == HK_CYCLE)
            {
                bool ok;
                byte a = Opacity.Cycle(h, out ok);
                SetStatus(ok ? Describe(h, a) : Loc.T("TransWin · 该窗口拒绝修改（可能需要管理员权限）", "TransWin · this window refused the change (may need admin rights)"));
                LogAction(HotkeyLine(id, h, ok, a));
            }
            else if (id == HK_RESET)
            {
                bool ok = Opacity.Apply(h, 255);
                SetStatus(ok ? Describe(h, 255) : Loc.T("TransWin · 该窗口拒绝修改", "TransWin · this window refused the change"));
                LogAction(HotkeyLine(id, h, ok, 255));
            }
            else if (id == HK_UP || id == HK_DOWN)
            {
                bool ok;
                byte a = Opacity.Step(h, id == HK_UP ? Opacity.WheelStep : -Opacity.WheelStep, out ok);
                SetStatus(ok ? Describe(h, a) : Loc.T("TransWin · 该窗口拒绝修改（可能需要管理员权限）", "TransWin · this window refused the change (may need admin rights)"));
                LogAction(HotkeyLine(id, h, ok, a));
            }
        }

        static string HotkeyLine(int id, IntPtr h, bool ok, byte alpha)
        {
            string name = id == HK_UP ? (upKey ?? "up") :
                          id == HK_DOWN ? (downKey ?? "down") :
                          id == HK_RESET ? (resetKey ?? "reset") : (cycleKey ?? "cycle");
            return "hotkey " + name + " tgt=0x" + h.ToInt64().ToString("x") +
                "(" + ClassOf(h) + ") ok=" + ok + " set=" + alpha + " readback=" + Opacity.GetAlpha(h);
        }

        /// 动作日志，和滚轮日志写进同一个文件，便于事后一次看全
        static void LogAction(string line)
        {
            string text = DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + "  " + line;
            lock (wheelLogLock)
            {
                wheelLog.AppendLine(text);
                if (wheelLog.Length > 200000)
                    wheelLog.Remove(0, 100000);
                wheelDumpDirty = true;
            }
        }

        static void Dbg(string msg)
        {
            if (!DebugLog)
                return;
            try
            {
                File.AppendAllText(Path.Combine(Path.GetTempPath(), "TransWin.debug.txt"),
                    DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + "  " + msg + Environment.NewLine);
            }
            catch { }
        }

        static IntPtr MouseHookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            // 钩子里绝不允许抛异常：抛到系统侧会导致钩子被摘掉，表现为"彻底失效"
            try
            {
                if (nCode < 0 || wParam.ToInt32() != Nat.WM_MOUSEWHEEL)
                    return Nat.CallNextHookEx(mouseHook, nCode, wParam, lParam);

                Nat.MSLLHOOKSTRUCT data =
                    (Nat.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Nat.MSLLHOOKSTRUCT));
                int delta = (short)((data.mouseData >> 16) & 0xFFFF);
                wheelSeen++;

                // 目标窗口 = 光标正下方那个顶层窗口（不再要求它必须是前台窗口）
                IntPtr under = Nat.WindowFromPoint(data.pt);
                IntPtr root = under == IntPtr.Zero ? IntPtr.Zero : Nat.GetAncestor(under, Nat.GA_ROOT);
                if (root == IntPtr.Zero)
                    root = under;
                IntPtr fg = Nat.GetForegroundWindow();
                IntPtr target = root != IntPtr.Zero ? root : fg;

                if (target == IntPtr.Zero || target == msgWin.Handle)
                {
                    WheelLog(data.pt, delta, IntPtr.Zero, under, root, fg, 0, "no-target", false, "");
                    return Nat.CallNextHookEx(mouseHook, nCode, wParam, lParam);
                }

                bool ctrl = (Nat.GetAsyncKeyState(Nat.VK_CONTROL) & 0x8000) != 0;
                bool alt = (Nat.GetAsyncKeyState(Nat.VK_MENU) & 0x8000) != 0;
                bool blocked = (Nat.GetAsyncKeyState(0x02) & 0x8000) != 0
                            || (Nat.GetAsyncKeyState(0x04) & 0x8000) != 0;

                // 桌面/任务栏一律不碰：桌面会把壁纸调透明，任务栏整窗 alpha 会把图标一起变淡
                if (IsShellOrDesktop(target) || IsTaskbar(target))
                {
                    WheelLog(data.pt, delta, target, under, root, fg, 0,
                        IsTaskbar(target) ? "taskbar (system transparency)" : "shell/desktop", false, "");
                    return Nat.CallNextHookEx(mouseHook, nCode, wParam, lParam);
                }

                string why;
                int offset = 0;
                bool hit = false;

                if (delta == 0)
                    why = "delta=0";
                else if (blocked)
                    why = "button-held";
                else
                {
                    Nat.RECT frame;
                    if (!Nat.TryGetFrameBounds(target, out frame))
                    {
                        why = "no-frame";
                    }
                    else
                    {
                        offset = data.pt.Y - frame.Top;
                        int band = CachedBand(target, frame);   // 只读缓存，绝不在这里探测
                        bool inX = data.pt.X >= frame.Left && data.pt.X < frame.Right;
                        hit = inX && offset >= 0 && offset < band;
                        why = "band=" + band + (inX ? "" : " out-of-x");
                    }
                }

                bool withMods = ctrl && alt;
                bool altOnly = alt && !ctrl;      // 只按住 Alt：窗口内任意位置都能调，最省事
                bool handle = !blocked && delta != 0 && (hit || withMods || altOnly);

                string result = "";

                if (handle)
                {
                    // 触控板一次滑动会拆成几十个 delta=2~30 的小事件，真实滚轮一格是 120。
                    // 所以先累计，凑够一格才走一步，否则一划就直接冲到极限。
                    int steps = AccumulateSteps(target, delta);
                    if (steps != 0)
                    {
                        bool ok;
                        byte a = Opacity.Step(target, steps * Opacity.WheelStep, out ok);
                        wheelHandled++;
                        result = "steps=" + steps + " ok=" + ok + " set=" + a + " readback=" + Opacity.GetAlpha(target);
                        SetStatus(ok ? Describe(target, a) : Loc.T("TransWin · 该窗口拒绝修改（可能需要管理员权限）", "TransWin · this window refused the change (may need admin rights)"));
                    }
                    else
                    {
                        result = "accumulating";
                    }
                }

                WheelLog(data.pt, delta, target, under, root, fg, offset,
                    (hit ? "title" : why) + (withMods ? " mods" : (altOnly ? " alt" : "")), handle, result);

                if (handle)
                    return (IntPtr)1;   // 吞掉这次滚轮，避免目标程序继续滚动
            }
            catch (Exception ex)
            {
                Dbg("hook exception: " + ex.GetType().Name + " " + ex.Message);
            }
            return Nat.CallNextHookEx(mouseHook, nCode, wParam, lParam);
        }

        // ---------- 滚轮累计：触控板的小 delta 攒够一格（120）才算一次 ----------
        const int WheelNotch = 120;
        static readonly object pendingLock = new object();
        static readonly Dictionary<IntPtr, int> pendingDelta = new Dictionary<IntPtr, int>();

        static int AccumulateSteps(IntPtr h, int delta)
        {
            lock (pendingLock)
            {
                int acc;
                pendingDelta.TryGetValue(h, out acc);
                acc += delta;

                int steps = acc / WheelNotch;
                if (steps != 0)
                    acc -= steps * WheelNotch;
                if (acc > WheelNotch) acc = WheelNotch;
                if (acc < -WheelNotch) acc = -WheelNotch;
                if (pendingDelta.Count > 64)
                    pendingDelta.Clear();
                pendingDelta[h] = acc;

                if (steps > 3) steps = 3;
                if (steps < -3) steps = -3;
                return steps;
            }
        }

        /// 光标是否正落在前台窗口的标题栏上（保留给诊断用）
        static bool IsOverTitleBar(IntPtr fg, Nat.POINT pt, bool log)
        {
            if (!Nat.IsWindow(fg))
                return false;

            IntPtr under = Nat.WindowFromPoint(pt);
            IntPtr root = under == IntPtr.Zero ? IntPtr.Zero : Nat.GetAncestor(under, Nat.GA_ROOT);
            if (root == IntPtr.Zero)
                root = under;
            if (root != fg)
                return false;

            Nat.RECT frame;
            if (!Nat.TryGetFrameBounds(fg, out frame))
                return false;

            int band = CachedBand(fg, frame);
            bool hit = pt.X >= frame.Left && pt.X < frame.Right
                    && pt.Y >= frame.Top && pt.Y < frame.Top + band;
            if (log) Dbg("  hit=" + hit + " band=" + band + " offset=" + (pt.Y - frame.Top));
            return hit;
        }

        static volatile int wheelSeen;

        /// 只读缓存：缺失时立刻返回标准带，并丢到后台线程去精算，保证钩子永远快
        static int CachedBand(IntPtr h, Nat.RECT frame)
        {
            int w = frame.Right - frame.Left;
            int hh = frame.Bottom - frame.Top;
            int now = Environment.TickCount;
            lock (bandLock)
            {
                BandEntry e;
                if (bandCache.TryGetValue(h, out e) && e.W == w && e.H == hh && unchecked(now - e.Tick) < 2000)
                    return e.Band;
            }
            ScheduleBand(h, frame);
            return Nat.CaptionBandHeight(h) + 4;
        }

        static void ScheduleBand(IntPtr h, Nat.RECT frame)
        {
            lock (bandLock)
            {
                if (bandPending.Contains(h))
                    return;
                bandPending.Add(h);
            }
            System.Threading.ThreadPool.QueueUserWorkItem(delegate(object state)
            {
                try
                {
                    int band = ComputeBand(h, frame);
                    lock (bandLock)
                    {
                        BandEntry e = new BandEntry();
                        e.Band = band;
                        e.Tick = Environment.TickCount;
                        e.W = frame.Right - frame.Left;
                        e.H = frame.Bottom - frame.Top;
                        bandCache[h] = e;
                    }
                    Dbg("band(async) 0x" + h.ToInt64().ToString("x") + " -> " + band);
                }
                catch (Exception ex)
                {
                    Dbg("band(async) failed: " + ex.Message);
                }
                finally
                {
                    lock (bandLock) { bandPending.Remove(h); }
                }
            });
        }

        /// 诊断用：把判定带算一遍并返回（不走缓存）
        internal static int BandForDiag(IntPtr h, Nat.RECT frame)
        {
            return ComputeBand(h, frame);
        }

        sealed class BandEntry
        {
            public int Band;
            public int Tick;
            public int W;
            public int H;
        }

        static readonly object bandLock = new object();
        static readonly Dictionary<IntPtr, BandEntry> bandCache = new Dictionary<IntPtr, BandEntry>();
        static readonly List<IntPtr> bandPending = new List<IntPtr>();

        // ---------- 滚轮日志：点托盘菜单即可抓 30 秒，便于定位"为什么不生效" ----------
        static readonly object wheelLogLock = new object();
        static StringBuilder wheelLog = new StringBuilder();
        static bool wheelDumpDirty;
        static DateTime wheelLogUntil = DateTime.MinValue;

        static void WheelLog(Nat.POINT pt, int delta, IntPtr target, IntPtr under, IntPtr root,
            IntPtr fg, int offset, string why, bool handled, string result)
        {
            // 交叉验证：钩子给的 pt 和系统实时光标位置是否一致（不一致说明坐标空间错位）
            Nat.POINT cur;
            string curText = "?";
            if (Nat.GetCursorPos(out cur))
                curText = "(" + cur.X + "," + cur.Y + ")";
            string cls = ClassOf(under);

            string line = string.Format(CultureInfo.InvariantCulture,
                "{0} delta={1,4} pt=({2},{3}) cur={4} offY={5,4} tgt=0x{6:x} under=0x{7:x}({8}) root=0x{9:x} fg=0x{10:x} {11} => {12} {13}",
                DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture), delta, pt.X, pt.Y, curText, offset,
                target.ToInt64(), under.ToInt64(), cls, root.ToInt64(), fg.ToInt64(), why,
                handled ? "HANDLED" : "pass", result);

            lock (wheelLogLock)
            {
                wheelLog.AppendLine(line);
                if (wheelLog.Length > 200000)
                    wheelLog.Remove(0, 100000);
                wheelDumpDirty = true;
            }
        }

        static string ClassOf(IntPtr h)
        {
            if (h == IntPtr.Zero)
                return "-";
            StringBuilder sb = new StringBuilder(128);
            try { Nat.GetClassName(h, sb, sb.Capacity); } catch { return "?"; }
            return sb.ToString();
        }

        /// 桌面和托盘等 shell 窗口一律不调（任务栏单独用 IsTaskbar 判断，也一律不调）
        static bool IsShellOrDesktop(IntPtr h)
        {
            string c = ClassOf(h);
            return c == "Progman" || c == "WorkerW"
                || c == "NotifyIconOverflowWindow" || c == "TopLevelWindowForOverflowXamlIsland"
                || c == "SysListView32" || c == "#32768";
        }

        /// 任务栏（主屏 Shell_TrayWnd + 副屏 Shell_SecondaryTrayWnd）
        internal static bool IsTaskbar(IntPtr h)
        {
            string c = ClassOf(h);
            return c == "Shell_TrayWnd" || c == "Shell_SecondaryTrayWnd";
        }

        internal static List<IntPtr> AllTaskbars()
        {
            List<IntPtr> list = new List<IntPtr>();
            try
            {
                Nat.EnumWindows(delegate(IntPtr h, IntPtr l)
                {
                    if (IsTaskbar(h))
                        list.Add(h);
                    return true;
                }, IntPtr.Zero);
            }
            catch { }
            return list;
        }

        /// 旧版本给任务栏挂过 WS_EX_LAYERED + LWA_ALPHA（图标也会一起变淡）。
        /// Win11 22H2+ 的 XAML 任务栏没法只调背景，所以升级后把遗留的分层样式清掉，恢复图标不透明。
        internal static void CleanupLegacyTaskbar()
        {
            foreach (IntPtr h in AllTaskbars())
            {
                int ex = Nat.GetWindowLong(h, Nat.GWL_EXSTYLE);
                if ((ex & Nat.WS_EX_LAYERED) == 0)
                    continue;
                Opacity.Apply(h, 255);   // 先把 alpha 复原，再摘掉分层样式
                ex = Nat.GetWindowLong(h, Nat.GWL_EXSTYLE);
                Nat.SetWindowLong(h, Nat.GWL_EXSTYLE, ex & ~Nat.WS_EX_LAYERED);
                LogAction("taskbar legacy layered style removed");
            }
        }

        /// 把滚轮记录落到文件，供事后排查（由定时器调用，不在钩子里做磁盘 I/O）
        static void DumpWheels()
        {
            string dump = null;
            lock (wheelLogLock)
            {
                if (!wheelDumpDirty)
                    return;
                wheelDumpDirty = false;
                dump = wheelLog.ToString();
            }
            try
            {
                File.WriteAllText(Path.Combine(Path.GetTempPath(), "TransWin.wheels.txt"), dump, Encoding.UTF8);
            }
            catch { }
        }

        internal static void StartWheelLog()
        {
            lock (wheelLogLock)
            {
                wheelLog.Length = 0;
                wheelLogUntil = DateTime.Now.AddSeconds(30);
                wheelSeen = 0;
            }
            SetStatus(Loc.T("TransWin · 正在记录滚轮，30 秒", "TransWin · logging wheel events for 30 s"));
            logTimer = new Timer();
            logTimer.Interval = 30000;
            logTimer.Tick += delegate
            {
                logTimer.Stop();
                logTimer.Dispose();
                logTimer = null;
                string dump;
                int seen;
                lock (wheelLogLock)
                {
                    wheelLogUntil = DateTime.MinValue;
                    seen = wheelSeen;
                    dump = wheelLog.Length == 0
                        ? Loc.T("(30 秒内没有收到任何滚轮事件)", "(no wheel events received in 30 s)")
                        : wheelLog.ToString();
                }
                if (dump.Length > 3500)
                    dump = dump.Substring(0, 3500) + Loc.T("\r\n…（后面还有，已截断）", "\r\n... (more, truncated)");
                string head = Loc.T("收到滚轮事件 " + seen + " 次。\r\n\r\n", seen + " wheel events received.\r\n\r\n") + dump +
                    Loc.T("\r\n\r\ntitle = 判定为命中标题栏； pass = 未处理（看 why 一列：band=判定带高度，" +
                          "out-of-x=横向出界，button-held=正按着鼠标键，no-target=没找到窗口）",
                          "\r\n\r\ntitle = hit the title bar; pass = not handled (see the why column: band = caption band height, " +
                          "out-of-x = outside horizontally, button-held = a mouse button is held, no-target = no window found)");
                MessageBox.Show(head, Loc.T("TransWin 滚轮日志", "TransWin wheel log"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            logTimer.Start();
        }

        static Timer logTimer;

        /// 三条判据取最大，再统一封顶：
        /// 1) DWM 标准标题栏高度（普通 Win32 窗口）
        /// 2) 问窗口自己这个点算不算 HTCAPTION（Chromium/Electron 的自绘标题栏会如实回答）
        /// 3) 顶部那条落在客户区子窗口里 => 应用自绘标题栏，兜底放宽到 44 逻辑像素（QQ 这类自己接管拖拽的）
        static int ComputeBand(IntPtr h, Nat.RECT frame)
        {
            double scale = Nat.DpiOf(h) / 96.0;
            int stdBand = Nat.CaptionBandHeight(h) + 4;
            int relaxed = (int)Math.Round(44 * scale);
            int probeCap = (int)Math.Round(56 * scale);
            int cap = (int)Math.Round(56 * scale);

            // 全屏窗口一律不放宽，免得把正文滚动也拦走
            if (IsFullscreen(h, frame))
            {
                Dbg("band: fullscreen std=" + stdBand);
                return stdBand;
            }

            int probe = ProbeCaptionBand(h, frame);
            int band = stdBand;
            if (probe > 0)
                band = Math.Max(band, Math.Min(probe + 8, probeCap));
            if (IsTopStripChild(h, frame))
                band = Math.Max(band, relaxed);
            if (band > cap)
                band = cap;

            Dbg(string.Format(CultureInfo.InvariantCulture,
                "band: std={0} probe={1} relaxed={2} cap={3} -> {4}", stdBand, probe, relaxed, cap, band));
            return band < 0 ? 0 : band;
        }

        /// 沿窗口顶边往下问 WM_NCHITTEST，返回连续 HTCAPTION 区域的高度
        static int ProbeCaptionBand(IntPtr h, Nat.RECT frame)
        {
            double scale = Nat.DpiOf(h) / 96.0;
            int height = frame.Bottom - frame.Top;
            int limit = Math.Min(height, (int)Math.Round(160 * scale));
            int width = frame.Right - frame.Left;
            int x = frame.Left + Math.Min(40, Math.Max(1, width / 4));

            int best = 0;
            for (int y = frame.Top + 2; y < frame.Top + limit; y += 6)
            {
                IntPtr lParam = (IntPtr)((y << 16) | (x & 0xFFFF));
                IntPtr result;
                IntPtr ok = Nat.SendMessageTimeout(h, Nat.WM_NCHITTEST, IntPtr.Zero, lParam,
                    Nat.SMTO_ABORTIFHUNG, 40, out result);
                if (ok == IntPtr.Zero)
                    break;                       // 窗口不响应（卡死），放弃探测
                if (result.ToInt32() == Nat.HTCAPTION)
                    best = y - frame.Top + 6;
                else if (best > 0)
                    break;                       // 已经离开标题区
            }
            return best;
        }

        /// 窗口顶部那条是不是客户区里的子窗口（说明标题栏是应用自己画的）
        static bool IsTopStripChild(IntPtr h, Nat.RECT frame)
        {
            Nat.POINT p;
            p.X = frame.Left + (frame.Right - frame.Left) / 2;
            p.Y = frame.Top + 3;
            IntPtr under = Nat.WindowFromPoint(p);
            if (under == IntPtr.Zero)
                return false;
            IntPtr root = Nat.GetAncestor(under, Nat.GA_ROOT);
            if (root == IntPtr.Zero)
                root = under;
            return root == h && under != h;
        }

        static bool IsFullscreen(IntPtr h, Nat.RECT frame)
        {
            try
            {
                IntPtr mon = Nat.MonitorFromWindow(h, 2);   // MONITOR_DEFAULTTOPRIMARY
                if (mon == IntPtr.Zero)
                    return false;
                Nat.MONITORINFO mi = new Nat.MONITORINFO();
                mi.cbSize = Marshal.SizeOf(typeof(Nat.MONITORINFO));
                if (!Nat.GetMonitorInfo(mon, ref mi))
                    return false;
                Nat.RECT m = mi.rcMonitor;
                return Math.Abs(frame.Left - m.Left) <= 2 && Math.Abs(frame.Top - m.Top) <= 2
                    && Math.Abs(frame.Right - m.Right) <= 2 && Math.Abs(frame.Bottom - m.Bottom) <= 2;
            }
            catch { return false; }
        }
    }
}
