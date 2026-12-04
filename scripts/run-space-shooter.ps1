# 运行太空射击：补齐 VFP6 运行时，并把表单放到原 exe 写死的 D:\新建文件夹
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $root 'projects\space-shooter'
$runtime = Join-Path $proj 'runtime'
$src = Join-Path $proj 'src'
$exe = Join-Path $proj 'packaged\game.exe'
$target = 'D:\新建文件夹'

foreach ($dll in 'VFP6R.DLL', 'VFP6RCHS.DLL', 'VFP6RENU.DLL') {
    if (-not (Test-Path (Join-Path $runtime $dll))) {
        throw "缺少运行时 $dll，请从 Release 或原目录补齐：$runtime"
    }
}
if (-not (Test-Path $exe)) { throw "找不到 $exe" }

New-Item -ItemType Directory -Force $target | Out-Null
Copy-Item (Join-Path $src '*') $target -Recurse -Force
Copy-Item (Join-Path $runtime '*.DLL') $target -Force

Write-Host "表单已就位：$target"
Write-Host "启动：$exe"
Start-Process -FilePath $exe -WorkingDirectory $target