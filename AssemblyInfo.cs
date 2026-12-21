// TransWin - 窗口透明化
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
using System.Reflection;
using System.Runtime.InteropServices;

#if EN
[assembly: AssemblyTitle("TransWin - Window Transparency")]
[assembly: AssemblyDescription("Uniform whole-window translucency for Windows (no blur): title-bar wheel / Alt+Up/Down / taskbar transparency / auto-start")]
#else
[assembly: AssemblyTitle("TransWin - 窗口透明化")]
[assembly: AssemblyDescription("任意窗口整窗半透明（不模糊）：标题栏滚轮 / Alt+上下键 / 任务栏透明 / 开机自启")]
#endif
[assembly: AssemblyProduct("TransWin")]
[assembly: AssemblyVersion("1.9.0.0")]
[assembly: AssemblyFileVersion("1.9.0.0")]
[assembly: ComVisible(false)]
