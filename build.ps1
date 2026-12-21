#requires -Version 5.1
# TransWin build script
# Copyright (C) 2026 SWSP-Git
#
# This program is free software: you can redistribute it and/or modify
# it under the terms of the GNU General Public License as published by
# the Free Software Foundation, either version 3 of the License, or
# (at your option) any later version.
#
# This program is distributed in the hope that it will be useful,
# but WITHOUT ANY WARRANTY; without even the implied warranty of
# MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
# GNU General Public License for more details.
#
# You should have received a copy of the GNU General Public License
# along with this program.  If not, see <https://www.gnu.org/licenses/>.
<#
    一键构建 TransWin（中文版 + 英文版，同一版本号，平行发布）
    用法: powershell -ExecutionPolicy Bypass -File build.ps1
          powershell -ExecutionPolicy Bypass -File build.ps1 -Lang zh   # 只构建中文版
          powershell -ExecutionPolicy Bypass -File build.ps1 -Lang en   # 只构建英文版
    产物: dist\TransWin.exe      中文版
          dist-en\TransWin.exe   英文版（编译时 /define:EN）
    依赖: .NET Framework 4.8 自带的 csc.exe（Windows 10/11 自带，无需安装）
#>
param(
    [ValidateSet('both', 'zh', 'en')]
    [string]$Lang = 'both'
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

function Find-Csc {
    $candidates = @(
        (Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'),
        (Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe')
    )
    foreach ($c in $candidates) {
        if (Test-Path $c) { return $c }
    }
    throw '找不到 csc.exe，请确认系统装有 .NET Framework 4.x'
}

$csc = Find-Csc
Write-Host "使用编译器: $csc"

# 1) 图标：缺失时用 IcoGen 生成
$ico = Join-Path $root 'TransWin.ico'
if (-not (Test-Path $ico)) {
    Write-Host '生成图标 TransWin.ico ...'
    Push-Location $root
    try {
        & $csc /nologo /codepage:65001 /target:exe /out:IcoGen.exe /r:System.dll /r:System.Drawing.dll IcoGen.cs
        if ($LASTEXITCODE -ne 0) { throw 'IcoGen 编译失败' }
        & .\IcoGen.exe
        if ($LASTEXITCODE -ne 0) { throw 'IcoGen 执行失败' }
    } finally {
        Pop-Location
    }
}

function Build-Edition {
    param([string]$OutDir, [switch]$English)

    New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

    Write-Host ("构建 {0} ..." -f (Join-Path $OutDir 'TransWin.exe'))
    $defs = @()
    if ($English) { $defs = @('/define:EN') }
    & $csc /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /warn:4 @defs `
        ("/out:" + (Join-Path $OutDir 'TransWin.exe')) `
        ("/win32icon:" + $ico) `
        /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
        (Join-Path $root 'TransWin.cs') (Join-Path $root 'AssemblyInfo.cs')
    if ($LASTEXITCODE -ne 0) { throw 'TransWin 编译失败' }

    Write-Host ("构建 {0} ..." -f (Join-Path $OutDir 'WndDiag.exe'))
    & $csc /nologo /codepage:65001 /target:exe /platform:anycpu /optimize+ @defs `
        ("/out:" + (Join-Path $OutDir 'WndDiag.exe')) `
        /r:System.dll /r:System.Drawing.dll `
        (Join-Path $root 'WndDiag.cs')
    if ($LASTEXITCODE -ne 0) { throw 'WndDiag 编译失败' }

    Copy-Item (Join-Path $root '使用说明.txt') (Join-Path $OutDir '使用说明.txt') -Force

    $exe = Join-Path $OutDir 'TransWin.exe'
    Write-Host ("  完成: {0}  ({1} 字节, 版本 {2})" -f $exe, (Get-Item $exe).Length, (Get-Item $exe).VersionInfo.FileVersion)
}

if ($Lang -eq 'both' -or $Lang -eq 'zh') {
    Build-Edition -OutDir (Join-Path $root 'dist')
}
if ($Lang -eq 'both' -or $Lang -eq 'en') {
    Build-Edition -OutDir (Join-Path $root 'dist-en') -English
}
