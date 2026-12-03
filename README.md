# mc-host

萌尘（mc）DLL 插件的独立宿主。给一个插件 DLL，它把机器人事件灌进去、把插件调用的 API 回吐成 JSON 行。

C# / .NET Framework 4 编出来的 32 位单文件程序，不依赖任何机器人框架：任何能起子进程、能读写管道的东西都能接它。

## 链路

```
调用方 ──JSON/stdio──▶ LiveHost.exe ──▶ 插件 DLL
调用方 ◀──JSON/stdio── LiveHost.exe ◀── 插件 API 调用
```

插件跑在独立进程里：它崩了、卡死、或者 64 位主程序装不下 32 位 DLL，都只死这一个进程，调用方照常。

## 目录

```
src/LiveHost.cs      宿主主程序：加载 DLL、把 stdcall 函数表交给插件、双向事件分发
src/ApiTable.g.cs    插件 API 表：20 个委托签名与表项装配
src/mcifClient.js    宿主客户端：起进程、逐行 JSON、号码映射、消息段转换（协议以此为准）
plugin/mc_host.js    可选的桥插件：把它接到 VanBot.Core 用；不用 Core 直接删
selftest.mjs         不启任何框架的链路自测
build.ps1            编译出 build/LiveHost.exe
```

`src/mcifClient.js` 是这套 stdio 协议的参考实现。要接到别的框架上，照它的读写顺序抄一遍即可，宿主不用改。

## 已实现的 API

`OutputLog`、`SendPrivateMsg`、`SendGroupMsg`、`SendChannelMsg`、`SendConsultMsg`、`AddGroup`、`WithdrawFriendMsg`、`WithdrawGroupMsg`、`ForwardMsg`、`ShareMusic`、`UploadImage`、`UploadChannelImage`、`GetGroupMemberList`、`GetGroupAdmin`、`GetAudioDownAddr`、`GetGroupFileAddr`、`GetGroupVideoAddr`、`GetRobotQQNick`、`Audio2TXT`、`SecretApi`。

插件调用表里没有的 API 时拿不到函数指针，会自己走失败分支，不影响其他功能。要补能力就在 `ApiTable.g.cs` 加委托、在 `LiveHost.cs` 的表项装配里挂上去。

## 编译

```
.\build.ps1
```

用 .NET Framework 自带的 `csc.exe` 直接编，不需要装 SDK。必须 `/platform:x86`：萌尘插件是 32 位 DLL，宿主位数不对时 `LoadLibrary` 直接返回 0，插件的 `Init` 根本不会执行。用 `/target:winexe` 是因为打开插件设置会弹窗，不该顺带一个控制台黑窗；消息仍然走 stdin/stdout 管道，显式按 UTF-8 读写。

## 自测

把 `build/LiveHost.exe` 和要测的 DLL 放在本目录（DLL 放 `plugins\` 下），然后：

```
node selftest.mjs
```

只验证传输链路：宿主起得来、号码编码是纯数字、事件进得去 DLL、回调回得来。插件是否已授权是插件自己的许可问题，未授权时它只回授权提示，不影响这个测试。

## 接到 VanBot.Core（可选）

`plugin/mc_host.js` 是把宿主接进框架的桥，连同 `src/mcifClient.js` 一起放进去：

```
app/bridge/mc/LiveHost.exe     build 出来的宿主
app/plugin/mc/*.dll            萌尘插件（自备）
app/plugin/ts/mc_host.js       桥插件
app/plugin/ts/mc_host/         mcifClient.js
```

每个 DLL 在 `config.json` 的 `plugins` 里各有一格开关，和 ts 插件一样独立；没有开关条目的默认启用，`mc_host` 自己关掉则整体不挂载。单独开某个插件的设置：`LiveHost.exe --plugin <dll> --qq <号> --setting`，只走 `Init` 和插件自己的 `Setting` 导出，不 `Enable`。

不用 VanBot.Core 的话这一节整段忽略，`plugin/` 可以删。

## 参考

- [wpyok168/MengCRobot](https://github.com/wpyok168/MengCRobot) — 萌尘框架的 C# SDK 与宿主示例。插件要实现的接口在 `MC_SDK/Interface`，回调怎么注册看 `MengCRobot/RegisterCore.cs`，`AppInfo` 里是插件说明的写法。这份 SDK 是公开的，本仓库的 API 表就是对着它和真实插件的导入签名补出来的。镜像：`https://gitee.com/wpyok500/MengCRobot`。
- 萌尘主程序本身闭源，不在本仓库内，也不分发。

## 范围

不含、也不会包含：萌尘插件 DLL、萌尘程序本体、插件词库与授权文件。这些是第三方的商业软件，各自的授权、分发与使用条件请自行确认并遵守。这里提供的只是让它们跑在框架之外的适配层。

许可：[AGPL-3.0](LICENSE)。
