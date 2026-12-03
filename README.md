# VanBot.Bridge.MC

把萌尘（mcif）DLL 插件接到 [VanBot.Core](https://github.com/Van-Zone/VanBot.Core) 的宿主。

仓库里只有桥本身：一个 32 位宿主程序的源码、stdio 协议客户端、单文件桥插件。萌尘的插件 DLL、萌尘本体、任何运行库都不在本仓库内。

## 链路

```
VanBot.Core 事件 ──JSON/stdio──▶ LiveHost.exe ──▶ 插件 DLL
VanBot.Core 发送 ◀──JSON/stdio── LiveHost.exe ◀── 插件 API 调用
```

插件跑在独立进程里：它崩了、卡死、或者 32 位和主程序位数不对付，都只死这一个进程，框架照常。

## 目录

```
src/LiveHost.cs      宿主主程序：加载 DLL、把 stdcall 函数表交给插件、双向事件分发
src/ApiTable.g.cs    插件 API 表：20 个委托签名与表项装配
src/mcifClient.js    宿主客户端：起进程、逐行 JSON、号码映射、消息段转换
plugin/mc_host.js    打包好的桥插件，放进 app/plugin/ts/
selftest.mjs         不启框架的链路自测
build.ps1            编译出 build/LiveHost.exe
```

## 已实现的 API

`OutputLog`、`SendPrivateMsg`、`SendGroupMsg`、`SendChannelMsg`、`SendConsultMsg`、`AddGroup`、`WithdrawFriendMsg`、`WithdrawGroupMsg`、`ForwardMsg`、`ShareMusic`、`UploadImage`、`UploadChannelImage`、`GetGroupMemberList`、`GetGroupAdmin`、`GetAudioDownAddr`、`GetGroupFileAddr`、`GetGroupVideoAddr`、`GetRobotQQNick`、`Audio2TXT`、`SecretApi`。

插件调用表里没有的 API 时拿不到函数指针，会自己走失败分支，不影响其他功能。要补能力就在 `ApiTable.g.cs` 加委托、在 `LiveHost.cs` 的表项装配里挂上去。

## 编译

```
.\build.ps1
```

用 .NET Framework 自带的 `csc.exe` 直接编，不依赖 SDK。必须 `/platform:x86`：萌尘插件是 32 位 DLL，宿主位数不对时 `LoadLibrary` 直接返回 0，插件的 `Init` 根本不会执行。用 `/target:winexe` 是因为打开插件设置会弹窗，不该顺带一个控制台黑窗；消息仍然走 stdin/stdout 管道。

## 装进框架

```
app/bridge/mc/LiveHost.exe     build 出来的宿主
app/plugin/mc/*.dll            萌尘插件（自备）
app/plugin/ts/mc_host.js       桥插件，同目录还需 mc_host/mcifClient.js
```

`config.json` 里每个 DLL 各有一格开关，和 ts 插件一样独立：

```json
{ "plugins": { "mc_host": { "enable": true }, "某插件": { "enable": true } } }
```

没有开关条目的 DLL 默认启用，`mc_host` 自己关掉则整体不挂载。插件数据目录统一是 `app/`，`app/LiveHost.exe` 是指向母版的硬链接，不复制内容。

单个插件单独开设置：`LiveHost.exe --plugin <dll> --qq <号> --setting`，只走 `Init` 和插件自己的 `Setting` 导出，不 `Enable`，避免只是打开设置就又跑一遍上线提醒。

## 自测

把 `build/LiveHost.exe` 和要测的 DLL 放在本目录（DLL 放 `plugins\` 下），然后：

```
node selftest.mjs
```

只验证传输链路：宿主起得来、号码编码是纯数字、事件进得去 DLL、回调回得来。插件是否已授权是插件自己的许可问题，未授权时它只回授权提示，不影响这个测试。

## 范围

不含、也不会包含：萌尘插件 DLL、萌尘程序本体、插件词库与授权文件。这些是第三方的商业软件，各自的授权、分发与使用条件请自行确认并遵守。仓库提供的只是让它们跑在这个框架里的适配层。

许可：[AGPL-3.0](LICENSE)。
