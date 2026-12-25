$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $root 'src/MdMyEditor/MdMyEditor.csproj'
$out = Join-Path $root 'artifacts/full'
$version = "v1.10"

dotnet publish $proj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true `
  -p:SatelliteResourceLanguages=zh-Hans `
  -o $out

$src = Join-Path $out 'MdMyEditor.exe'
$dst = Join-Path $out "MdMyEditor_full_$version.exe"
Copy-Item -LiteralPath $src -Destination $dst -Force
Write-Host "完整绿色版已生成：$dst"
