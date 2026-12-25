$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $root 'src/MdMyEditor/MdMyEditor.csproj'

# 产物文件名版本标识（如 v1.10），与程序集版本（csproj Version）分开管理
$version = "v1.10"
Write-Host "构建版本：$version"

foreach ($s in @('publish-lite.ps1','publish-full.ps1','publish-offline.ps1')) {
    & (Join-Path $PSScriptRoot $s)
    if (-not $?) { throw "$s 执行失败" }
}

# 编译 Inno Setup 脚本（若已安装 iscc）
$iscc = Get-Command iscc -ErrorAction SilentlyContinue
if ($iscc) {
    foreach ($iss in @('install-online.iss','install-offline.iss')) {
        $script = Join-Path $PSScriptRoot $iss
        # 替换版本号占位
        $content = Get-Content $script -Raw
        $content = $content -replace '#define MyAppVersion "[^"]*"', "#define MyAppVersion `"$version`""
        $tmp = Join-Path $PSScriptRoot ("_tmp_" + $iss)
        Set-Content -Path $tmp -Value $content -Encoding UTF8
        & iscc $tmp
        Remove-Item $tmp -Force
    }
    Write-Host "安装包已生成到 artifacts/"
} else {
    Write-Warning "未找到 iscc.exe（Inno Setup 编译器）。已跳过安装包编译，请安装 Inno Setup 6.1+ 后手动编译两个 .iss 脚本。"
}

Write-Host "全部产物位于：$root/artifacts"
