$ErrorActionPreference = "Stop"
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$wpfDir = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"
$outExe = Join-Path $dir "AntigravityLauncher.exe"
$src = Join-Path $dir "Program.cs"

# 尝试从本机 Antigravity.exe 提取图标嵌入，若不存在则复用仓库内 app.ico
$icoPath = Join-Path $dir "app.ico"
$agyExe = Join-Path $env:LOCALAPPDATA "Programs\antigravity\Antigravity.exe"
$iconArg = @()
if (Test-Path $agyExe) {
    try {
        Add-Type -AssemblyName System.Drawing
        $icon = [System.Drawing.Icon]::ExtractAssociatedIcon($agyExe)
        $fs = [System.IO.File]::OpenWrite($icoPath)
        $icon.Save($fs)
        $fs.Close()
    } catch {}
}
if (Test-Path $icoPath) {
    $iconArg = @("/win32icon:`"$icoPath`"")
}

$args = @(
    "/nologo",
    "/codepage:65001",
    "/target:winexe",
    "/platform:anycpu",
    "/optimize+",
    "/out:`"$outExe`"",
    "/r:`"$wpfDir\PresentationCore.dll`"",
    "/r:`"$wpfDir\PresentationFramework.dll`"",
    "/r:`"$wpfDir\WindowsBase.dll`"",
    "/r:System.Xaml.dll",
    "/r:System.Web.Extensions.dll",
    "/r:Microsoft.CSharp.dll"
) + $iconArg + @("`"$src`"")

& $csc @args
if ($LASTEXITCODE -ne 0) {
    throw "编译失败，退出码: $LASTEXITCODE"
}
Get-Item $outExe | Select-Object Name, Length, LastWriteTime
