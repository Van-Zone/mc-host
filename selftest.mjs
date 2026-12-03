// 自测：不启动框架，直接把「框架事件」喂给桥，检查编码与链路是否打通。
//
// 用法：把 build\LiveHost.exe 和要测的 DLL（放 plugins\）摆在本目录，再 node selftest.mjs
//
// 只验证传输链路：宿主能起、数字编码稳定、事件能进 DLL、回调能回灌。
// 插件是否已授权属于插件自己的许可问题（未授权时它只会回授权提示，不影响本测试）。
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { McHost } from "./src/mcClient.js";

const HOME = path.dirname(fileURLToPath(import.meta.url)); // 本仓库根目录
const BOT = "selftest";
const DIR = path.join(HOME, "selftest"); // 自测单独一间，不碰正式数据
const DLL = path.join(HOME, "plugins", "溯光.dll");

fs.rmSync(DIR, { recursive: true, force: true });
fs.mkdirSync(DIR, { recursive: true });

const got = [];
const host = new McHost({
    botId: BOT,
    // 既不给 selfId 也不给 qq：验证兜底路径不会崩
    dll: DLL,
    masterExe: path.join(HOME, "LiveHost.exe"),
    runtimeRoot: HOME,
    runtimeDir: DIR,
    onLog: (m) => console.log("  [log]", m),
    onSend: ({ scene, number, text }) => {
        const target = host.idmap.toTarget(number);
        got.push({ scene, number, text, target });
        console.log(
            `  [send:${scene}] ${number} -> ${target ? target.groupId ?? target.userId : "未知"} :: ${text.slice(0, 60)}`,
        );
    },
});

await host.start();
console.log(`就绪: ${host.plugin?.name ?? "?"} ｜机器人号 ${host.aiqq}`);

const gid = "45927050998@chatroom";
const uid = "wxid_csnw57dy4sqz22";
const gq = host.idmap.toNumber("group", gid);
const uq = host.idmap.toNumber("private", uid);
console.log(`编码: 群 ${gid} -> ${gq}；用户 ${uid} -> ${uq}`);

await host.push("group", { group: gq, user: uq, msg: "溯光查词", card: "测试", authority: 0, random: "1" });
await new Promise((r) => setTimeout(r, 1200));
await host.stop();

const ok =
    host.plugin?.name === "溯光" &&
    /^\d+$/.test(host.aiqq) &&
    /^\d+$/.test(gq) &&
    /^\d+$/.test(uq) &&
    got.length > 0;
console.log(`\n结果：宿主回调 ${got.length} 条`);
console.log(ok ? "PASS：链路通了（编码为纯数字，事件进 DLL，回调能回来）" : "FAIL：链路没通");
process.exitCode = ok ? 0 : 1;
