# 编译 32 位宿主。萌尘插件是 32 位 DLL，宿主必须同为 x86，
# 否则 LoadLibrary 会直接返回 0，插件的 Init 根本不会被执行。
#
# 用 /target:winexe 而不是 exe：插件设置窗口弹出来时不该带一个控制台黑窗。
# 消息仍然走 stdin/stdout 管道，宿主内部自己按 UTF-8 读写。
$ErrorActionPreference = "Stop"

$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw "找不到 .NET Framework 4 的 csc.exe" }

New-Item -ItemType Directory "$here\build" -Force | Out-Null
& $csc /nologo /target:winexe /platform:x86 /utf8output /out:"$here\build\LiveHost.exe" `
    "$here\src\LiveHost.cs" "$here\src\ApiTable.g.cs"
if ($LASTEXITCODE -ne 0) { throw "LiveHost 编译失败" }

Write-Output "ok: $here\build\LiveHost.exe"
