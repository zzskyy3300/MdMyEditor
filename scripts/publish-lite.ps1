$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $root 'src/MdMyEditor/MdMyEditor.csproj'
$out = Join-Path $root 'artifacts/lite'
$version = "v1.10"

dotnet publish $proj -c Release -r win-x64 --self-contained false `
  -p:PublishSingleFile=true -o $out

$src = Join-Path $out 'MdMyEditor.exe'
$dst = Join-Path $out "MdMyEditor_lite_$version.exe"
Copy-Item -LiteralPath $src -Destination $dst -Force
Write-Host "极简版已生成：$dst"
