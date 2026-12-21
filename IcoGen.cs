// IcoGen - 生成多尺寸 ICO（PNG 帧），仅供打包使用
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
// 编译/运行: csc /nologo /codepage:65001 /target:exe /out:IcoGen.exe /r:System.Drawing.dll IcoGen.cs && IcoGen.exe
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

internal static class IcoGen
{
    static void Main()
    {
        int[] sizes = { 16, 24, 32, 48, 64, 128, 256 };
        List<byte[]> frames = new List<byte[]>();

        foreach (int s in sizes)
        {
            using (Bitmap bmp = new Bitmap(s, s, PixelFormat.Format32bppArgb))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                float pad = s * 0.08f;
                float w = s - pad * 2;
                float h = s * 0.72f;
                float y = (s - h) / 2f;
                float radius = Math.Max(1.5f, s * 0.12f);

                using (GraphicsPath path = Rounded(pad, y, w, h, radius))
                {
                    // 蓝色渐变填充（呼应"整窗半透明"的观感）
                    using (LinearGradientBrush fill = new LinearGradientBrush(
                        new RectangleF(pad, y, w, h),
                        Color.FromArgb(245, 29, 78, 216),
                        Color.FromArgb(245, 96, 165, 250),
                        LinearGradientMode.Vertical))
                        g.FillPath(fill, path);
                    // 白色描边
                    float pens = Math.Max(1f, s / 16f);
                    using (Pen pen = new Pen(Color.FromArgb(240, 255, 255, 255), pens))
                        g.DrawPath(pen, path);
                }

                // 小尺寸时加一条横线，让它看起来像窗口标题栏
                if (s >= 24)
                {
                    float pens = Math.Max(1f, s / 18f);
                    using (Pen bar = new Pen(Color.FromArgb(210, 255, 255, 255), pens))
                    {
                        float by = y + Math.Max(2f, h * 0.28f);
                        g.DrawLine(bar, pad + w * 0.18f, by, pad + w * 0.82f, by);
                    }
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    frames.Add(ms.ToArray());
                }
            }
        }

        string outPath = Path.Combine(Environment.CurrentDirectory, "TransWin.ico");
        using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
        using (BinaryWriter bw = new BinaryWriter(fs))
        {
            bw.Write((ushort)0);              // reserved
            bw.Write((ushort)1);              // type = icon
            bw.Write((ushort)sizes.Length);   // count

            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                int s = sizes[i];
                bw.Write((byte)(s >= 256 ? 0 : s));   // width
                bw.Write((byte)(s >= 256 ? 0 : s));   // height
                bw.Write((byte)0);                    // colors
                bw.Write((byte)0);                    // reserved
                bw.Write((ushort)1);                  // planes
                bw.Write((ushort)32);                 // bit count
                bw.Write(frames[i].Length);
                bw.Write(offset);
                offset += frames[i].Length;
            }
            foreach (byte[] f in frames)
                bw.Write(f);
        }

        Console.WriteLine("wrote " + outPath + " (" + new FileInfo(outPath).Length + " bytes, " + sizes.Length + " frames)");
    }

    static GraphicsPath Rounded(float x, float y, float w, float h, float r)
    {
        GraphicsPath p = new GraphicsPath();
        float d = r * 2;
        p.AddArc(x, y, d, d, 180, 90);
        p.AddArc(x + w - d, y, d, d, 270, 90);
        p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        p.AddArc(x, y + h - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}
