//
// mc_host —— 把萌尘（mcif）插件 DLL 接到 VanBot.Core 的插件桥
//
// 隔离模型：
//   框架(本插件)  ──stdio JSON──▶  LiveHost.exe(32位独立进程)  ──▶  目标 .dll
//
// 目录约定（全部相对框架根 app）：
//   bridge/mc/            宿主程序（只放桥，不放插件/账号数据）
//   idmap.json            萌尘所有账号的号码反查表，按 AIQQ 分组
//   app/                  插件数据直接放根目录（插件数据 / 溯光词库）
//   plugin/mc/*.dll       萌尘插件
//   plugin/ts/mc_host   本插件与宿主客户端
//
// 挂载规则：
//   框架里启用的每个账号 × plugin/mc 下「已启用」的 DLL。
//   每个 DLL 在 config.json 的 plugins 里各有一格，和 ts 插件一样独立开关：
//     "plugins": { "mc_host": { "enable": true }, "溯光": { "enable": true }, "桃乐丝AI助手": { "enable": false } }
//   没有开关条目的 DLL 默认启用（老配置 / 手动丢 DLL 进来的人不用改 config）；
//   mc_host 自身关掉时整体不挂载。
//   数据目录统一就是 app/（所有 DLL 共用，不分单个/多个）；app/LiveHost.exe
//   是指向 bridge/mc 母版的硬链接，不复制内容、不额外占空间。
//
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "url";
import { definePlugin } from "../../src/core/pluginContext.js";
import { McifHost, segmentsToText, textToSegments } from "./mc_host/mcifClient.js";

const HERE = path.dirname(fileURLToPath(import.meta.url)); // app/plugin/ts
const APP_ROOT = path.resolve(HERE, "..", ".."); // 框架根 app
const FW_ROOT = APP_ROOT; // 框架目录
const MCIF_HOME = path.join(APP_ROOT, "bridge", "mc"); // mc 宿主目录
const MCIF_DATA = APP_ROOT; // 插件数据直接放 app 根目录
const DLL_DIR = path.join(APP_ROOT, "plugin", "mc");

function readFrameworkBots() {
    try {
        const raw = JSON.parse(fs.readFileSync(path.join(FW_ROOT, "config.json"), "utf8"));
        return (raw?.bots ?? []).filter((b) => b?.botId && b.enable !== false);
    } catch {
        return [];
    }
}

// 读 config.json 的 plugins 开关表；DLL 没有条目 = 默认启用
function readPluginSwitches() {
    try {
        const raw = JSON.parse(fs.readFileSync(path.join(FW_ROOT, "config.json"), "utf8"));
        const plugins = raw?.plugins;
        return plugins && typeof plugins === "object" ? plugins : {};
    } catch {
        return {};
    }
}

function discoverPlugins() {
    let files;
    try {
        files = fs.readdirSync(DLL_DIR).filter((f) => /\.dll$/i.test(f));
    } catch {
        return [];
    }
    const switches = readPluginSwitches();
    return files.map((f) => {
        const name = path.basename(f, path.extname(f));
        const cfg = switches[name];
        // 只认显式 enable:false 为关闭；没条目、或写成旧式 true/false 简写，都当启用
        const enabled = !(cfg && typeof cfg === "object" && cfg.enable === false);
        return { name, dll: path.join(DLL_DIR, f), enabled };
    });
}

function buildEntries() {
    const bots = readFrameworkBots();
    // 只给「已启用」的 DLL 建条目；被关掉的 DLL 不进列表，也不会被拉起来
    const plugins = discoverPlugins().filter((p) => p.enabled);
    const entries = [];
    for (const b of bots) {
        const botId = String(b.botId);
        const multi = plugins.length > 1;
        for (const p of plugins) {
            entries.push({
                botId,
                dll: p.dll,
                plugin: p.name,
                masterExe: path.join(MCIF_HOME, "LiveHost.exe"),
                runtimeRoot: MCIF_DATA,
                // 数据目录统一就是 app/ 本身：所有 DLL 的 插件数据/、溯光词库/ 都直接放在 app 根下，
                // 不按插件名再套一层文件夹。app/LiveHost.exe 是指向 bridge/mc 母版的硬链接。
                runtimeDir: MCIF_DATA,
                key: `${botId}#${p.name}`,
                fixed: {},
                alias: {},
                groups: [],
                enabled: true,
            });
        }
    }
    return entries;
}
function roleToAuthority(event) {
    const raw = event?.raw ?? {};
    const role = String(raw?.sender?.role ?? raw?.member_role ?? raw?.role ?? "").toLowerCase();
    if (role === "owner" || role === "群主") return 2;
    if (role === "admin" || role === "administrator" || role === "管理") return 1;
    return 0;
}

function clipLogText(text, max = 80) {
    const s = String(text ?? "").replace(/\s+/g, " ").trim();
    return s.length > max ? s.slice(0, max) + "…" : s;
}

// 日志用：纯数字号码直接原样显示，非纯数字才走 idmap 转换
function logNumber(idmap, scene, id) {
    const raw = String(id ?? "");
    if (/^-?\d+$/.test(raw)) return raw;
    return idmap.toNumber(scene, raw);
}

export default definePlugin(
    {
        name: "mc_host",
        version: "0.1.0",
        description: "把萌尘(mcif)插件DLL接入VanBot：DLL跑在独立进程，插件只做事件翻译与发送回灌",
        requiresCapabilities: ["text"],
        permissions: ["user"],
    },
    (ctx) => {
        const hosts = new Map();
        const bots = new Map();
        const caps = new Map();
        let entries = [];

        function tag(entry, multi) {
            return multi ? `${entry.botId}:${entry.plugin}` : entry.botId;
        }

        async function startHost(entry, selfId, multi) {
            const t = tag(entry, multi);
            const h = new McifHost({
                botId: entry.botId,
                qq: entry.qq,
                selfId,
                dll: entry.dll,
                masterExe: entry.masterExe,
                runtimeRoot: entry.runtimeRoot,
                runtimeDir: entry.runtimeDir,
                fixed: entry.fixed,
                onLog: (m) => console.log(`[mcif:${t}] ${m}`),
                onSend: async ({ scene, number, text }) => {
                    try {
                        const bot = bots.get(entry.botId);
                        if (!bot) return console.warn(`[mcif:${t}] 还没有事件，无法确定要发往哪个 bot`);

                        let target = h.idmap.toTarget(number, scene);
                        const alias = entry.alias?.[String(number)];
                        if (!target && alias) target = alias.groupId ? { groupId: alias.groupId } : { userId: alias.userId };
                        if (!target) {
                            console.warn(`[mcif:${t}] 插件要发往未知号码 ${number}，已丢弃（可在配置的 alias 里指定落点）`);
                            return;
                        }

                        const key = target.groupId ? `g:${target.groupId}` : `u:${target.userId}`;
                        await bot.sendMsg(target, textToSegments(text, h.idmap), { capabilities: caps.get(key) });
                    } catch (e) {
                        console.error(`[mcif:${t}] 发送失败:`, e?.message ?? e);
                    }
                },
            });
            await h.start();
            console.log(
                `[mcif:${t}] 插件已就绪: ${h.plugin?.name ?? "?"} ｜机器人号 ${h.aiqq}` +
                    (h.pluginOwnerNumber ? ` ｜插件主人号 ${h.pluginOwnerNumber}` : " ｜插件未配主人"),
            );
            hosts.set(entry.key, h);
            return h;
        }

        async function pushTo(h, entry, event, multi) {
            const t = tag(entry, multi);
            const text = segmentsToText(event.message, h.idmap);
            if (event.groupId) {
                if (entry.groups?.length && !entry.groups.includes(String(event.groupId))) return;
                const g = h.idmap.toNumber("group", event.groupId);
                const u = h.idmap.toNumber("private", event.userId);
                console.log(
                    `[mcif:${t}] 收到群消息 群号 ${logNumber(h.idmap, "group", event.groupId)}` +
                        `｜发送人号码 ${logNumber(h.idmap, "private", event.userId)}：${clipLogText(text) || "[非文本]"}`,
                );
                await h.push("group", {
                    group: g,
                    user: u,
                    msg: text,
                    card: String(event.raw?.sender?.card ?? event.raw?.sender?.name ?? ""),
                    authority: roleToAuthority(event),
                    random: String((event.raw?.message_id ?? event.time ?? 0) >>> 0),
                });
            } else {
                const u = h.idmap.toNumber("private", event.userId);
                console.log(
                    `[mcif:${t}] 收到私聊 发送人号码 ${logNumber(h.idmap, "private", event.userId)}：${clipLogText(text) || "[非文本]"}`,
                );
                await h.push("private", {
                    user: u,
                    msg: text,
                    card: String(event.raw?.sender?.card ?? event.raw?.sender?.name ?? ""),
                });
            }
        }

        return {
            async onEnable() {
                entries = buildEntries();
            },

            async onEvent(event, bot) {
                if (!event?.botId) return;
                if (event.postType !== "group_message" && event.postType !== "private_message") return;

                // 每条消息都重新读一遍开关表：桌面端改了 config 里某个 DLL 的 enable 后，
                // 不用重启也能生效；被关掉的 DLL 对应的 LiveHost 顺手停掉
                entries = buildEntries();
                const list = entries.filter((e) => e.botId === event.botId && e.enabled);
                if (!list.length) return;
                const multi = list.length > 1;
                const alive = new Set(list.map((e) => e.key));
                for (const key of [...hosts.keys()]) {
                    if (key.startsWith(event.botId + "#") && !alive.has(key)) {
                        const h = hosts.get(key);
                        hosts.delete(key);
                        try {
                            await h.stop();
                            console.log(`[mcif:${key}] 插件已停用，宿主已关闭`);
                        }
                        catch (e) {
                            console.error(`[mcif:${key}] 停用宿主失败:`, e?.message ?? e);
                        }
                    }
                }

                bots.set(event.botId, bot);

                for (const entry of list) {
                    if (!entry.dll || !fs.existsSync(entry.dll)) continue;
                    if (hosts.has(entry.key)) continue;
                    try {
                        await startHost(entry, event.selfId, multi);
                    } catch (e) {
                        console.error(`[mc_host] ${entry.key} 启动失败:`, e?.message ?? e);
                    }
                }

                const key = event.groupId ? `g:${event.groupId}` : `u:${event.userId}`;
                if (event.capabilities) caps.set(key, event.capabilities);

                for (const entry of list) {
                    const h = hosts.get(entry.key);
                    if (!h) continue;
                    try {
                        await pushTo(h, entry, event, multi);
                    } catch (e) {
                        console.error(`[mcif:${tag(entry, multi)}] 转发失败:`, e?.message ?? e);
                    }
                }
            },

            async onDisable() {
                for (const h of hosts.values()) await h.stop();
                hosts.clear();
                bots.clear();
                caps.clear();
            },
        };
    },
);



