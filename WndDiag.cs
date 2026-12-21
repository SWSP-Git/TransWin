// WndDiag - 诊断任意窗口能否被做成半透明，以及失败原因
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
// 编译: csc /nologo /codepage:65001 /target:exe /platform:anycpu /out:WndDiag.exe /r:System.Drawing.dll WndDiag.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace WndDiag
{
    /// 界面语言：/define:EN 编译为英文版，否则中文版
    internal static class L
    {
#if EN
        public const bool En = true;
#else
        public const bool En = false;
#endif
        public static string T(string zh, string en) { return En ? en : zh; }
    }

    internal static class Nat
    {
        public const int GWL_EXSTYLE = -20;
        public const int GWL_STYLE = -16;

        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_NOREDIRECTIONBITMAP = 0x00200000;
        public const int WS_EX_COMPOSITED = 0x02000000;
        public const int WS_EX_APPWINDOW = 0x00040000;
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_TOOLWINDOW = 0x00000080;

        public const int WS_CHILD = 0x40000000;

        public const uint LWA_COLORKEY = 0x1;
        public const uint LWA_ALPHA = 0x2;

        public const uint GA_ROOT = 2;
        public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        public const int DWMWA_CLOAKED = 14;

        public const int WCA_ACCENT_POLICY = 19;
        public const int ACCENT_DISABLED = 0;
        public const int ACCENT_ENABLE_TRANSPARENTGRADIENT = 2;
        public const int ACCENT_ENABLE_BLURBEHIND = 3;
        public const int ACCENT_ENABLE_ACRYLICBLURBEHIND = 4;

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        public struct ACCENT_POLICY
        {
            public int AccentState;
            public int AccentFlags;
            public uint GradientColor;
            public int AnimationId;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWCOMPOSITIONATTRIBDATA
        {
            public int Attrib;
            public IntPtr pvData;
            public int cbData;
        }

        public delegate bool EnumProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr l);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder sb, int max);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder sb, int max);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowTextLength(IntPtr h);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll", SetLastError = true)] public static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll", SetLastError = true)] public static extern int SetWindowLong(IntPtr h, int i, int v);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool SetLayeredWindowAttributes(IntPtr h, uint key, byte alpha, uint flags);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool GetLayeredWindowAttributes(IntPtr h, out uint key, out byte alpha, out uint flags);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool SetWindowCompositionAttribute(IntPtr h, ref WINDOWCOMPOSITIONATTRIBDATA data);
        [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr h, uint flags);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool GetWindowRect(IntPtr h, out RECT r);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int attr, out RECT r, int size);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttributeInt(IntPtr h, int attr, out int v, int size);
        [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool BringWindowToTop(IntPtr h);
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId2(IntPtr h, IntPtr p);
        [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
        [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint a, uint b, bool at);

        public static bool TryFrame(IntPtr h, out RECT r)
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
    }

    internal sealed class WinInfo
    {
        public IntPtr Hwnd;
        public string Title = "";
        public string Cls = "";
        public string Exe = "";
        public int ExStyle;
        public bool HadLayered;
        public byte OrigAlpha;
        public uint OrigKey;
        public uint OrigFlags;
        public bool Cloaked;

        public bool Layered { get { return (ExStyle & Nat.WS_EX_LAYERED) != 0; } }
        public bool NoRedir { get { return (ExStyle & Nat.WS_EX_NOREDIRECTIONBITMAP) != 0; } }

        public string Flags()
        {
            StringBuilder sb = new StringBuilder();
            if (Layered) sb.Append("LAYERED,");
            if (NoRedir) sb.Append("NOREDIR,");
            if ((ExStyle & Nat.WS_EX_COMPOSITED) != 0) sb.Append("COMPOSITED,");
            if ((ExStyle & Nat.WS_EX_TRANSPARENT) != 0) sb.Append("TRANSPARENT,");
            if ((ExStyle & Nat.WS_EX_TOPMOST) != 0) sb.Append("TOPMOST,");
            if ((ExStyle & Nat.WS_EX_TOOLWINDOW) != 0) sb.Append("TOOL,");
            string s = sb.ToString();
            return s.Length == 0 ? "-" : s.TrimEnd(',');
        }
    }

    internal static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            try { Console.OutputEncoding = Encoding.UTF8; } catch { }
            EnableDpi();

            if (args.Length >= 2 && args[0] == "--visual")
            {
                IntPtr h;
                if (!TryHwnd(args[1], out h))
                    return 2;
                return VisualTest(h);
            }
            if (args.Length >= 2 && args[0] == "--accent")
            {
                IntPtr h;
                if (!TryHwnd(args[1], out h))
                    return 2;
                return AccentTest(h, true);
            }
            if (args.Length >= 2 && args[0] == "--accentvis")
            {
                IntPtr h;
                if (!TryHwnd(args[1], out h))
                    return 2;
                return AccentVisual(h, args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : Nat.ACCENT_ENABLE_TRANSPARENTGRADIENT);
            }

            List<WinInfo> list = Collect();
            Console.WriteLine(L.T("hwnd        exstyle    flags                 apiset             进程            类名 / 标题",
                                   "hwnd        exstyle    flags                 apiset             process        class / title"));
            Console.WriteLine(new string('-', 150));
            foreach (WinInfo w in list)
            {
                string api = ProbeLayered(w);
                Console.WriteLine("{0,-11} 0x{1:x8} {2,-21} {3,-18} {4,-15} {5} | {6}",
                    "0x" + w.Hwnd.ToInt64().ToString("x"), w.ExStyle, w.Flags(), api,
                    Trunc(w.Exe, 15), Trunc(w.Cls, 30), Trunc(w.Title, 46));
            }
            Console.WriteLine();
            Console.WriteLine(L.T("apiset 说明：OK=设置成功且能读回；DENIED=拒绝访问(UIPI，目标进程完整性更高，需管理员)；",
                                   "apiset legend: OK=set and read back; DENIED=access denied (UIPI, target runs at higher integrity, needs admin);"));
            Console.WriteLine(L.T("            FAIL=其他失败；LAYERED=本来就分层。NOREDIR 的窗口即使返回 OK 也可能没有视觉效果。",
                                   "               FAIL=other failure; LAYERED=already layered. Windows with NOREDIR may report OK without any visual effect."));
            return 0;
        }

        static string ProbeLayered(WinInfo w)
        {
            if (!w.Layered)
            {
                int prev = Nat.SetWindowLong(w.Hwnd, Nat.GWL_EXSTYLE, w.ExStyle | Nat.WS_EX_LAYERED);
                int err = Marshal.GetLastWin32Error();
                if (prev == 0 && err != 0)
                {
                    return err == 5 ? "DENIED" : ("FAIL:" + err);
                }
            }

            byte testAlpha = 200;
            bool ok = Nat.SetLayeredWindowAttributes(w.Hwnd, w.OrigKey, testAlpha, Nat.LWA_ALPHA | (w.OrigFlags & Nat.LWA_COLORKEY));
            int e = Marshal.GetLastWin32Error();

            // 还原
            if (w.HadLayered)
            {
                Nat.SetLayeredWindowAttributes(w.Hwnd, w.OrigKey, w.OrigAlpha, w.OrigFlags);
            }
            else
            {
                Nat.SetLayeredWindowAttributes(w.Hwnd, w.OrigKey, 255, Nat.LWA_ALPHA);
                Nat.SetWindowLong(w.Hwnd, Nat.GWL_EXSTYLE, w.ExStyle);
            }

            if (!ok)
                return e == 5 ? "DENIED" : ("FAIL:" + e);
            return "OK";
        }

        static int AccentTest(IntPtr h, bool verbose)
        {
            WinInfo w = Describe(h);
            if (verbose)
                Console.WriteLine("target: " + w.Flags() + " " + w.Cls + " | " + w.Title);

            int[] states = { Nat.ACCENT_ENABLE_TRANSPARENTGRADIENT, Nat.ACCENT_ENABLE_BLURBEHIND };
            foreach (int st in states)
            {
                bool ok = SetAccent(h, st, 2, 0x40FFFFFF);
                int err = Marshal.GetLastWin32Error();
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture,
                    "accent state={0} -> {1}{2}", st, ok ? "OK" : "FAIL",
                    ok ? "" : (" err=" + err)));
            }
            bool back = SetAccent(h, Nat.ACCENT_DISABLED, 0, 0);
            Console.WriteLine("accent reset -> " + back);
            return 0;
        }

        static bool SetAccent(IntPtr h, int state, int flags, uint gradient)
        {
            Nat.ACCENT_POLICY ap = new Nat.ACCENT_POLICY();
            ap.AccentState = state;
            ap.AccentFlags = flags;
            ap.GradientColor = gradient;
            ap.AnimationId = 0;

            int size = Marshal.SizeOf(typeof(Nat.ACCENT_POLICY));
            IntPtr ptr = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.StructureToPtr(ap, ptr, false);
                Nat.WINDOWCOMPOSITIONATTRIBDATA data = new Nat.WINDOWCOMPOSITIONATTRIBDATA();
                data.Attrib = Nat.WCA_ACCENT_POLICY;
                data.pvData = ptr;
                data.cbData = size;
                return Nat.SetWindowCompositionAttribute(h, ref data);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        /// 视觉验证：截图 → 设成很透明 → 再截图 → 比较差异 → 还原
        static int VisualTest(IntPtr h)
        {
            WinInfo w = Describe(h);
            Console.WriteLine("target: 0x{0:x} {1} {2} | {3}", h.ToInt64(), w.Flags(), w.Cls, w.Title);

            // 尽量把目标窗口提到前台，避免被其他窗口遮挡导致误判
            ForceForeground(h);
            System.Threading.Thread.Sleep(500);

            Nat.RECT r;
            if (!Nat.TryFrame(h, out r))
            {
                Console.WriteLine(L.T("取窗口矩形失败", "Failed to get the window rectangle"));
                return 1;
            }
            Console.WriteLine("frame=({0},{1})-({2},{3})", r.Left, r.Top, r.Right, r.Bottom);

            Bitmap before = Grab(r);
            if (before == null)
                return 1;
            System.Threading.Thread.Sleep(320);
            Bitmap baseline = Grab(r);
            if (baseline == null)
                return 1;
            double baseDiff = MeanDiff(before, baseline);
            before.Dispose();

            byte prevAlpha = 255;
            bool hadLayered = (Nat.GetWindowLong(h, Nat.GWL_EXSTYLE) & Nat.WS_EX_LAYERED) != 0;
            uint k = 0; byte a = 0; uint f = Nat.LWA_ALPHA;
            if (hadLayered && Nat.GetLayeredWindowAttributes(h, out k, out a, out f))
                prevAlpha = a;

            int ex = Nat.GetWindowLong(h, Nat.GWL_EXSTYLE);
            if ((ex & Nat.WS_EX_LAYERED) == 0)
                Nat.SetWindowLong(h, Nat.GWL_EXSTYLE, ex | Nat.WS_EX_LAYERED);

            bool ok = Nat.SetLayeredWindowAttributes(h, k, 60, Nat.LWA_ALPHA);
            int err = Marshal.GetLastWin32Error();
            System.Threading.Thread.Sleep(450);

            Bitmap after = Grab(r);

            // 还原
            if (hadLayered)
                Nat.SetLayeredWindowAttributes(h, k, prevAlpha, f);
            else
            {
                Nat.SetLayeredWindowAttributes(h, k, 255, Nat.LWA_ALPHA);
                Nat.SetWindowLong(h, Nat.GWL_EXSTYLE, ex);
            }
            System.Threading.Thread.Sleep(250);

            if (after == null)
                return 1;

            double diff = MeanDiff(baseline, after);
            baseline.Dispose();
            after.Dispose();

            Console.WriteLine("SetLayeredWindowAttributes(alpha=60) -> {0}{1}", ok ? "OK" : "FAIL", ok ? "" : (" err=" + err));
            Console.WriteLine(L.T("基线差异(未改动) = {0:F2}   效果差异(设透明后) = {1:F2}",
                                   "baseline diff (untouched) = {0:F2}   effect diff (after alpha) = {1:F2}"), baseDiff, diff);
            Console.WriteLine(diff > baseDiff * 2.0 + 3.0
                ? L.T("结论：这条路径对该窗口【有效】。", "Conclusion: this path WORKS on this window.")
                : L.T("结论：API 成功但画面没变 —— 该窗口不吃 WS_EX_LAYERED 透明度。", "Conclusion: API succeeded but the picture did not change - this window ignores WS_EX_LAYERED alpha."));
            return 0;
        }

        /// 视觉验证：用 SetWindowCompositionAttribute 的 accent 尝试让窗口透出背景
        static int AccentVisual(IntPtr h, int state)
        {
            WinInfo w = Describe(h);
            Console.WriteLine("target: 0x{0:x} {1} {2} | {3}", h.ToInt64(), w.Flags(), w.Cls, w.Title);
            ForceForeground(h);
            System.Threading.Thread.Sleep(500);

            Nat.RECT r;
            if (!Nat.TryFrame(h, out r))
                return 1;

            Bitmap before = Grab(r);
            if (before == null)
                return 1;

            bool ok = SetAccent(h, state, 2, 0x80FFFFFF);   // 半透明白，alpha 0x80
            int err = Marshal.GetLastWin32Error();
            System.Threading.Thread.Sleep(450);
            Bitmap after = Grab(r);

            SetAccent(h, Nat.ACCENT_DISABLED, 0, 0);
            System.Threading.Thread.Sleep(250);

            if (after == null)
                return 1;
            double diff = MeanDiff(before, after);
            before.Dispose();
            after.Dispose();

            Console.WriteLine("accent state={0} -> {1}{2}", state, ok ? "OK" : "FAIL", ok ? "" : (" err=" + err));
            Console.WriteLine(L.T("画面平均差异 = {0:F2} / 255", "average picture diff = {0:F2} / 255"), diff);
            Console.WriteLine(diff > 6.0
                ? L.T("结论：accent 对该窗口【有可见效果】。", "Conclusion: accent has a VISIBLE effect on this window.")
                : L.T("结论：accent 该状态下画面无明显变化。", "Conclusion: accent shows no clear change in this state."));
            return 0;
        }

        static Bitmap Grab(Nat.RECT r)
        {
            int w = r.Right - r.Left;
            int h = r.Bottom - r.Top;
            if (w <= 0 || h <= 0 || w > 8000 || h > 8000)
                return null;
            try
            {
                Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                    g.CopyFromScreen(r.Left, r.Top, 0, 0, new Size(w, h));
                return bmp;
            }
            catch { return null; }
        }

        static double MeanDiff(Bitmap a, Bitmap b)
        {
            int w = Math.Min(a.Width, b.Width);
            int h = Math.Min(a.Height, b.Height);
            long sum = 0;
            long n = 0;
            for (int y = 0; y < h; y += 4)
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

        static void ForceForeground(IntPtr h)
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

        static List<WinInfo> Collect()
        {
            List<WinInfo> list = new List<WinInfo>();
            Nat.EnumWindows(delegate(IntPtr h, IntPtr l)
            {
                if (!Nat.IsWindowVisible(h))
                    return true;
                int len = Nat.GetWindowTextLength(h);
                if (len <= 0)
                    return true;
                int style = Nat.GetWindowLong(h, Nat.GWL_STYLE);
                if ((style & Nat.WS_CHILD) != 0)
                    return true;

                WinInfo w = Describe(h);
                if (w.Cls == "Progman" || w.Cls == "WorkerW" || w.Cls == "Shell_TrayWnd")
                    return true;
                list.Add(w);
                return true;
            }, IntPtr.Zero);
            return list;
        }

        static WinInfo Describe(IntPtr h)
        {
            WinInfo w = new WinInfo();
            w.Hwnd = h;

            StringBuilder sb = new StringBuilder(512);
            Nat.GetClassName(h, sb, sb.Capacity);
            w.Cls = sb.ToString();

            sb = new StringBuilder(512);
            Nat.GetWindowText(h, sb, sb.Capacity);
            w.Title = sb.ToString();

            w.ExStyle = Nat.GetWindowLong(h, Nat.GWL_EXSTYLE);
            w.HadLayered = (w.ExStyle & Nat.WS_EX_LAYERED) != 0;
            uint k; byte a; uint f;
            if (w.HadLayered && Nat.GetLayeredWindowAttributes(h, out k, out a, out f))
            {
                w.OrigKey = k; w.OrigAlpha = a; w.OrigFlags = f;
            }
            else
            {
                w.OrigFlags = Nat.LWA_ALPHA;
                w.OrigAlpha = 255;
            }

            uint pid = 0;
            Nat.GetWindowThreadProcessId(h, out pid);
            try
            {
                w.Exe = System.Diagnostics.Process.GetProcessById((int)pid).ProcessName;
            }
            catch { w.Exe = "pid" + pid; }

            return w;
        }

        static bool TryHwnd(string s, out IntPtr h)
        {
            h = IntPtr.Zero;
            long v;
            bool ok;
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                ok = long.TryParse(s.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v);
            else
                ok = long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v);
            if (!ok) return false;
            h = new IntPtr(v);
            return Nat.IsWindow(h);
        }

        static string Trunc(string s, int n)
        {
            if (s == null) return "";
            return s.Length <= n ? s : s.Substring(0, n - 1) + "…";
        }

        static void EnableDpi()
        {
            try { if (Nat.SetProcessDpiAwarenessContext(new IntPtr(-4))) return; } catch { }
            try { if (Nat.SetProcessDpiAwarenessContext(new IntPtr(-3))) return; } catch { }
            try { Nat.SetProcessDPIAware(); } catch { }
        }
    }
}
