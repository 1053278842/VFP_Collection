# 运行太空射击
# 优先用打包好的启动器（会自动把表单铺到 D:\新建文件夹，再启动 game.exe）
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $root 'projects\space-shooter'
$launcher = Join-Path $proj 'packaged\Space_Launcher.exe'

if (Test-Path $launcher) {
    Write-Host "启动器：$launcher"
    Start-Process -FilePath $launcher -WorkingDirectory (Split-Path $launcher)
    return
}

# 没有启动器时的手动方式
$runtime = Join-Path $proj 'runtime'
$src = Join-Path $proj 'src'
$exe = Join-Path $proj 'packaged\game.exe'
$target = 'D:\新建文件夹'

foreach ($dll in 'VFP6R.DLL', 'VFP6RCHS.DLL', 'VFP6RENU.DLL') {
    if (-not (Test-Path (Join-Path $runtime $dll))) {
        throw "缺少运行时 $dll：$runtime"
    }
}
if (-not (Test-Path $exe)) { throw "找不到 $exe" }

New-Item -ItemType Directory -Force $target | Out-Null
Copy-Item (Join-Path $src '*') $target -Recurse -Force
Copy-Item (Join-Path $runtime '*.DLL') $target -Force

Write-Host "表单已就位：$target"
Start-Process -FilePath $exe -WorkingDirectory $target