#requires -Version 5.1
<#
    一键构建 TransWin
    用法: powershell -ExecutionPolicy Bypass -File build.ps1
    产物: dist\TransWin.exe  dist\WndDiag.exe  dist\使用说明.txt
    依赖: .NET Framework 4.8 自带的 csc.exe（Windows 10/11 自带，无需安装）
#>
param(
    [string]$OutDir = (Join-Path $PSScriptRoot 'dist')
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

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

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

# 2) 主程序
Write-Host '构建 TransWin.exe ...'
& $csc /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /warn:4 `
    ("/out:" + (Join-Path $OutDir 'TransWin.exe')) `
    ("/win32icon:" + $ico) `
    /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
    (Join-Path $root 'TransWin.cs') (Join-Path $root 'AssemblyInfo.cs')
if ($LASTEXITCODE -ne 0) { throw 'TransWin 编译失败' }

# 3) 诊断工具
Write-Host '构建 WndDiag.exe ...'
& $csc /nologo /codepage:65001 /target:exe /platform:anycpu /optimize+ `
    ("/out:" + (Join-Path $OutDir 'WndDiag.exe')) `
    /r:System.dll /r:System.Drawing.dll `
    (Join-Path $root 'WndDiag.cs')
if ($LASTEXITCODE -ne 0) { throw 'WndDiag 编译失败' }

# 4) 文档
Copy-Item (Join-Path $root '使用说明.txt') (Join-Path $OutDir '使用说明.txt') -Force

$exe = Join-Path $OutDir 'TransWin.exe'
Write-Host ("完成: {0}  ({1} 字节, 版本 {2})" -f $exe, (Get-Item $exe).Length, (Get-Item $exe).VersionInfo.FileVersion)
