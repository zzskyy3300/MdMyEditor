$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$fullOut = Join-Path $root 'artifacts/full'
$stage = Join-Path $root 'artifacts/offline-stage-v1.10'
$version = "v1.10"
$zipOut = Join-Path $root "artifacts/MdMyEditor-offline-$version.zip"

if (-not (Test-Path (Join-Path $fullOut 'MdMyEditor.exe'))) {
    throw "Please run publish-full.ps1 first"
}

# 不递归删除中间目录，直接覆盖复制，避免触发批量删除保护
New-Item -ItemType Directory -Force -Path $stage | Out-Null

Copy-Item (Join-Path $fullOut 'MdMyEditor.exe') (Join-Path $stage 'MdMyEditor.exe')

# Copy fixed-version WebView2 runtime
$webviewRoot = Join-Path $PSScriptRoot 'webview2'
Write-Host "WebView2 root: $webviewRoot"
$runtimeDirs = @(Get-ChildItem -LiteralPath $webviewRoot -Directory | Where-Object { $_.Name -like 'Microsoft.WebView2.FixedVersionRuntime.*' })
Write-Host "Matched dirs: $($runtimeDirs.Count)"
if ($runtimeDirs.Count -eq 0) {
    throw "WebView2 fixed version runtime not found. Run prepare-runtime.ps1 first."
}
Write-Host "Runtime dir: $($runtimeDirs[0].FullName)"

$target = Join-Path $stage 'WebView2Runtime'
New-Item -ItemType Directory -Force -Path $target | Out-Null
Copy-Item -Path (Join-Path $runtimeDirs[0].FullName '*') -Destination $target -Recurse -Force

if (Test-Path $zipOut) { Remove-Item $zipOut -Force }
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zipOut -CompressionLevel Optimal

Write-Host "Offline portable package created: $zipOut"
