$ErrorActionPreference = 'Stop'
param(
    [string]$DotNetVersion = '10.0.16',
    [string]$WebView2Version = '159.0.4402.78',
    [string]$WebView2Guid = 'bedba21e-005c-4139-81c2-3d01146d4940'
)

$root = Split-Path -Parent $PSScriptRoot
$dotnetDir = Join-Path $PSScriptRoot 'runtime'
$webviewDir = Join-Path $PSScriptRoot 'webview2'
New-Item -ItemType Directory -Force -Path $dotnetDir, $webviewDir | Out-Null

# 1. .NET Desktop Runtime 安装器（SHA256 见 install-online.iss）
$dotnetExe = Join-Path $dotnetDir "windowsdesktop-runtime-$DotNetVersion-win-x64.exe"
if (-not (Test-Path $dotnetExe)) {
    $url = "https://builds.dotnet.microsoft.com/dotnet/WindowsDesktop/$DotNetVersion/windowsdesktop-runtime-$DotNetVersion-win-x64.exe"
    Write-Host "下载 .NET Desktop Runtime $DotNetVersion ..."
    Invoke-WebRequest -Uri $url -OutFile $dotnetExe -UseBasicParsing
} else {
    Write-Host "已存在：$dotnetExe"
}

# 2. WebView2 固定版本运行时（cab 约 437 MB）
# 直链来自微软官方页面 developer.microsoft.com/zh-cn/microsoft-edge/webview2
# 格式：https://msedge.sf.dl.delivery.mp.microsoft.com/filestreamingservice/files/{GUID}/Microsoft.WebView2.FixedVersionRuntime.{版本}.x64.cab
# 注意：GUID 与版本一一对应，升级版本时需从官方页面重新获取 GUID。
$zip = Join-Path $webviewDir "Microsoft.WebView2.FixedVersionRuntime.$WebView2Version.x64.cab"
$dest = Join-Path $webviewDir "Microsoft.WebView2.FixedVersionRuntime.$WebView2Version.x64"
if (-not (Test-Path (Join-Path $dest 'msedgewebview2.exe'))) {
    $url = "https://msedge.sf.dl.delivery.mp.microsoft.com/filestreamingservice/files/$WebView2Guid/Microsoft.WebView2.FixedVersionRuntime.$WebView2Version.x64.cab"
    Write-Host "下载 WebView2 固定版本 $WebView2Version（约 437 MB，请耐心等待）..."
    try {
        Invoke-WebRequest -Uri $url -OutFile $zip -UseBasicParsing
    } catch {
        Write-Warning "自动下载失败。请手动下载：$url"
        Write-Warning "下载后放到：$zip"
        throw
    }
    Write-Host "解压（必须用 expand -F:*，不要用资源管理器）..."
    New-Item -ItemType Directory -Force -Path $dest | Out-Null
    & expand.exe $zip -F:* $dest | Out-Null

    # cab 解压后会多套一层同名子目录，需把内容上移一层，
    # 确保 $dest 直接包含 msedgewebview2.exe（browserExecutableFolder 要求）
    $nested = Join-Path $dest "Microsoft.WebView2.FixedVersionRuntime.$WebView2Version.x64"
    if (Test-Path (Join-Path $nested 'msedgewebview2.exe')) {
        Get-ChildItem $nested -Force | Move-Item -Destination $dest -Force
        Remove-Item $nested -Recurse -Force
    }
} else {
    Write-Host "已存在：$dest"
}

if (-not (Test-Path (Join-Path $dest 'msedgewebview2.exe'))) {
    throw "解压后未找到 msedgewebview2.exe，请检查目录结构：browserExecutableFolder 必须指向直接含该文件的目录。"
}

Write-Host "运行时准备完成。"
