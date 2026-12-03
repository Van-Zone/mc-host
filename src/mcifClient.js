// mcifClient.js —— 萌尘插件（mcif DLL）宿主客户端
// 职责：把「框架的通用事件」翻译成 mcif 的 QQ 语义，把 mcif 的回调翻译回「框架的发送目标」。
// 不含任何 VanBot 内核依赖，可单独测试；DLL 始终运行在独立 32 位进程里（LiveHost.exe），
// 进程挂了不影响框架，重启也只影响这一个 bot。

import { spawn } from "node:child_process";
import { createInterface } from "node:readline";
import fs from "node:fs";
import path from "node:path";
import { createRequire } from "node:module";

const require = createRequire(import.meta.url);

// ─── ID 映射 ────────────────────────────────────────────────────────────
// mcif 侧一切 ID 都是 64 位整数；框架侧是字符串（雪花 / oc_xxx / 负数群号）。
// 规则：纯数字 ID 原样透传；非纯数字（wxid、十六进制串等）才哈希成数字，并落盘反查表还原。
const FNV_OFFSET = 0xcbf29ce484222325n;
const FNV_PRIME = 0x100000001b3n;
// 萌尘插件是易语言写的，数字用 double 存；超过 2^53 会丢精度（群号回传时对不上）。
// 所以虚拟号必须压在 52 位以内，约 4.5e15，16 位十进制。
const MASK52 = (1n << 52n) - 1n;

export function hashToNumber(str) {
    let h = FNV_OFFSET;
    const s = String(str);
    for (let i = 0; i < s.length; i++) {
        h ^= BigInt(s.charCodeAt(i));
        h = (h * FNV_PRIME) & 0xffffffffffffffffn;
    }
    const n = h & MASK52;
    return (n < 100000000n ? n + 100000000n : n).toString();
}

function emptySection() {
    return { fwd: new Map(), rev: new Map(), aiqq: "" };
}

// 同一个 idmap.json 由所有账号共享：按 AIQQ 分组，内存里也共享同一份 sections，
// 避免每个 McifHost 各自读一份、保存时互相覆盖。文件里不写 botId，降低被误改/篡改风险。
const SHARED_STORES = new Map();

function getStore(file) {
    let store = SHARED_STORES.get(file);
    if (store) return store;
    store = { file, loaded: false, sections: new Map() };
    SHARED_STORES.set(file, store);
    return store;
}

function addEntries(section, entries) {
    for (const [k, v] of Object.entries(entries ?? {})) {
        section.fwd.set(k, String(v));
        section.rev.set(String(v), {
            scene: k.slice(0, 1) === "g" ? "group" : "private",
            id: k.slice(2),
        });
    }
}

function loadStore(store) {
    if (store.loaded) return;
    if (!fs.existsSync(store.file)) {
        store.loaded = true;
        return;
    }
    const raw = JSON.parse(fs.readFileSync(store.file, "utf8"));
    if (!raw || typeof raw.bots !== "object" || Array.isArray(raw.bots)) {
        throw new Error("[mcif] idmap.json 格式错误：顶层必须是 { bots: { <AIQQ>: { ...映射 } } }");
    }
    for (const [aiqq, entries] of Object.entries(raw.bots)) {
        if (!/^-?\d+$/.test(aiqq)) {
            throw new Error(
                `[mcif] idmap.json 格式错误：bots 的键必须是 AIQQ，现在是 "${aiqq}"；旧格式不再兼容`,
            );
        }
        if (!entries || typeof entries !== "object" || Array.isArray(entries)) {
            throw new Error(`[mcif] idmap.json 格式错误：bots["${aiqq}"] 必须是号码映射表`);
        }
        // 旧格式 bots[botId] = { aiqq, entries } 不再迁移，直接报错
        if (Object.prototype.hasOwnProperty.call(entries, "aiqq") ||
            Object.prototype.hasOwnProperty.call(entries, "entries")) {
            throw new Error(
                `[mcif] idmap.json 是旧格式（bots["${aiqq}"] 里还有 aiqq/entries），请删除后重新生成`,
            );
        }
        const section = emptySection();
        section.aiqq = aiqq;
        addEntries(section, entries);
        store.sections.set(aiqq, section);
    }
    store.loaded = true;
}

function sectionFor(store, aiqq) {
    const key = String(aiqq ?? "");
    let section = store.sections.get(key);
    if (!section) {
        section = emptySection();
        section.aiqq = key;
        store.sections.set(key, section);
    }
    return section;
}

function saveStore(store) {
    const bots = {};
    for (const section of store.sections.values()) {
        if (!section.aiqq) continue;
        bots[section.aiqq] = Object.fromEntries(section.fwd);
    }
    try {
        fs.mkdirSync(path.dirname(store.file), { recursive: true });
        fs.writeFileSync(store.file, JSON.stringify({ bots }, null, 2));
    } catch (e) {
        console.error("[mcif] 映射表写入失败:", e?.message ?? e);
    }
}

export class IdMap {
    constructor(file, aiqq) {
        this.file = file;
        this.store = getStore(file);
        this.load(aiqq);
    }

    load(aiqq) {
        loadStore(this.store);
        this.section = sectionFor(this.store, aiqq);
        this.fwd = this.section.fwd;
        this.rev = this.section.rev;
    }

    get aiqq() {
        return this.section.aiqq;
    }

    save() {
        saveStore(this.store);
    }

    // 配置里的固定映射：让「主人」这种身份能对上插件里写死的号
    setFixed(scene, id, number) {
        const k = `${scene === "group" ? "g" : "u"}:${id}`;
        this.fwd.set(k, String(number));
        this.rev.set(String(number), { scene, id: String(id) });
        this.save();
    }

    toNumber(scene, id) {
        if (id === undefined || id === null || id === "") return "0";
        const raw = String(id);
        // 数字 ID（含负数群号）本身就是可用的 QQ 号/群号，原样透传，不再哈希
        if (/^-?\d+$/.test(raw)) return raw;
        const k = `${scene === "group" ? "g" : "u"}:${raw}`;
        let n = this.fwd.get(k);
        if (!n) {
            n = hashToNumber(k);
            this.fwd.set(k, n);
            this.rev.set(n, { scene, id: raw });
            this.save();
        }
        return n;
    }

    toTarget(number, scene = "") {
        const raw = String(number);
        const hit = this.rev.get(raw);
        if (hit) return hit.scene === "group" ? { groupId: hit.id } : { userId: hit.id };
        // 数字 ID 没有反查表时，按调用场景直接当原号码使用
        if (/^-?\d+$/.test(raw)) {
            if (scene === "group") return { groupId: raw };
            if (scene === "private") return { userId: raw };
        }
        return null;
    }
}

// ─── 文本编解码 ─────────────────────────────────────────────────────────
// 框架消息段 → mcif 能看懂的 QQ 文本（CQ 码形式，绝大多数萌尘插件都按这个形态做判断）
export function segmentsToText(segs, idmap) {
    if (typeof segs === "string") return segs;
    const list = Array.isArray(segs) ? segs : [];
    let out = "";
    for (const seg of list) {
        const type = String(seg?.type ?? "");
        const d = seg?.data ?? {};
        switch (type) {
            case "text":
                out += String(d.text ?? "");
                break;
            case "at":
                out += `[CQ:at,qq=${idmap.toNumber("private", d.qq)}]`;
                break;
            case "image":
                out += `[CQ:image,file=${d.file ?? d.url ?? ""}]`;
                break;
            case "face":
                out += `[CQ:face,id=${d.id ?? ""}]`;
                break;
            case "record":
                out += `[CQ:record,file=${d.file ?? ""}]`;
                break;
            case "reply":
                break; // 引用在 QQ 语义里不进正文
            case "dice":
            case "rps":
            case "poke":
                out += `[CQ:${type}]`;
                break;
            default:
                out += "";
        }
    }
    return out.trim() ? out : out;
}

// mcif 返回的文本 → 框架消息段（只还原最常见的三种；其余原样当文本，交给内核能力降级）
export function textToSegments(text, idmap) {
    const s = String(text ?? "");
    const segs = [];
    const re = /\[CQ:(at|image|face|record),([^\]]*)\]/g;
    let last = 0;
    let m;
    while ((m = re.exec(s))) {
        if (m.index > last) segs.push({ type: "text", data: { text: s.slice(last, m.index) } });
        const kv = Object.fromEntries(
            m[2].split(",").map((x) => {
                const i = x.indexOf("=");
                return [x.slice(0, i), x.slice(i + 1)];
            }),
        );
        if (m[1] === "at") {
            const hit = idmap.toTarget(kv.qq, "private");
            if (hit?.userId) segs.push({ type: "at", data: { qq: hit.userId } });
            else segs.push({ type: "text", data: { text: "@" + (kv.qq ?? "") } });
        } else if (m[1] === "image") {
            segs.push({ type: "image", data: { file: kv.file ?? "", url: kv.file ?? "" } });
        } else if (m[1] === "face") {
            segs.push({ type: "face", data: { id: kv.id ?? "" } });
        } else {
            segs.push({ type: "record", data: { file: kv.file ?? "" } });
        }
        last = m.index + m[0].length;
    }
    if (last < s.length) segs.push({ type: "text", data: { text: s.slice(last) } });
    if (segs.length === 0) segs.push({ type: "text", data: { text: s } });
    return segs;
}

// 插件真正的配置是 GBK 的「配置.txt」（config.ini 只是它的一个镜像）。
// 这里只做一件必要的事：把「默认开群」置为真，否则桥第一次见到新微信群时插件会整条丢弃。
// 主人身份不在这里处理——桥只做转发；谁是主人由插件自己的配置决定。
function ensureAutoOpen(dir) {
    const changed = [];
    let iconv = null;
    try {
        iconv = require("iconv-lite");
    } catch {
        return changed; // 没有编码库就跳过，不影响主流程
    }
    const walk = (p, depth) => {
        if (depth > 3) return;
        let items = [];
        try {
            items = fs.readdirSync(p, { withFileTypes: true });
        } catch {
            return;
        }
        for (const it of items) {
            const sub = path.join(p, it.name);
            if (it.isDirectory()) {
                walk(sub, depth + 1);
            } else if (it.name === "配置.txt") {
                const buf = fs.readFileSync(sub);
                const txt = iconv.decode(buf, "gb18030");
                const next = txt.replace(/^默认开群=.*$/m, "默认开群=真");
                if (next !== txt) {
                    fs.writeFileSync(sub, iconv.encode(next, "gb18030"));
                    changed.push(sub);
                }
            }
        }
    };
    walk(dir, 0);
    return changed;
}

// 列出各「词库\<号>\配置.txt」，供只读解析（插件真正的配置是 GBK 的 配置.txt）
function findVocabConfigs(runtimeDir) {
    const list = [];
    try {
        for (const d of fs.readdirSync(runtimeDir, { withFileTypes: true })) {
            if (!d.isDirectory() || !d.name.includes("词库")) continue;
            const base = path.join(runtimeDir, d.name);
            for (const c of fs.readdirSync(base, { withFileTypes: true })) {
                if (c.isDirectory()) list.push(path.join(base, c.name, "配置.txt"));
            }
        }
    } catch {
        /* 忽略 */
    }
    return list.filter((p) => fs.existsSync(p));
}

// 找「带授权的词库目录」——插件按 词库\<AIQQ>\ 存数据，里面 内部\授权.txt 必须真有
// 「<目录名>|1|」这一行，不能只看文件存在，否则别的号的授权行也会让目录被误认。
function findAuthedVocabDirs(runtimeDir) {
    const out = [];
    try {
        for (const d of fs.readdirSync(runtimeDir, { withFileTypes: true })) {
            if (!d.isDirectory() || !d.name.includes("词库")) continue;
            const base = path.join(runtimeDir, d.name);
            for (const c of fs.readdirSync(base, { withFileTypes: true })) {
                if (!c.isDirectory() || !/^\d+$/.test(c.name)) continue;
                const lic = path.join(base, c.name, "内部", "授权.txt");
                if (!fs.existsSync(lic)) continue;
                try {
                    const txt = fs.readFileSync(lic, "utf8");
                    // 授权行格式：<机器人号>|1|<码>，第二位 1 才是"已授权"
                    if (new RegExp(`^${c.name}\\|1\\|`, "m").test(txt)) out.push(c.name);
                } catch {
                    /* 忽略 */
                }
            }
        }
    } catch {
        /* 忽略 */
    }
    return [...new Set(out)].sort((a, b) => a.localeCompare(b, "en", { numeric: true }));
}

// 同一个词库目录只能归一个 bot，避免两个账号都选中第一个授权目录而拿到同一个 AIQQ。
const AUTHED_CLAIMS = new Map();

function claimAuthedDir(runtimeDir, botId, candidates, preferred) {
    const root = path.resolve(runtimeDir);
    const usable = candidates.filter((d) => {
        const owner = AUTHED_CLAIMS.get(`${root}\0${d}`);
        return !owner || owner === botId;
    });
    const pick = usable.includes(preferred) ? preferred : usable[0];
    if (!pick) return "";
    AUTHED_CLAIMS.set(`${root}\0${pick}`, botId);
    return pick;
}

// ─── 宿主进程 ───────────────────────────────────────────────────────────
// 读插件自己的 config.ini，把 AIQQ / 主人QQ 这类"插件内部锚点"取出来，
// 这样框架侧不用手写 qq、不用手写主人映射。
function readPluginIni(runtimeDir) {
    const out = { aiqq: "", ownerQQ: "", iniPath: "" };
    try {
        const base = path.join(runtimeDir, "插件数据");
        for (const name of fs.readdirSync(base, { withFileTypes: true })) {
            if (!name.isDirectory()) continue;
            const ini = path.join(base, name.name, "config.ini");
            if (!fs.existsSync(ini)) continue;
            const txt = fs.readFileSync(ini, "utf8");
            const ai = /AIQQ\s*=\s*(\d+)/.exec(txt);
            const own = /主人QQ\s*=\s*(\d+)/.exec(txt);
            if (ai) out.aiqq = ai[1];
            if (own) out.ownerQQ = own[1];
            out.iniPath = ini;
            break;
        }
    } catch {
        /* 没有配置就当没锚点 */
    }
    // config.ini 里没写主人号时，退到词库的 配置.txt（GBK）里读，纯只读
    if (!out.ownerQQ) {
        for (const v of findVocabConfigs(runtimeDir)) {
            try {
                const iconv = require("iconv-lite");
                const t = iconv.decode(fs.readFileSync(v), "gb18030");
                const m = /^主人QQ\s*=\s*(\d[\d,]*)/m.exec(t);
                if (m) {
                    out.ownerQQ = m[1].replace(/,/g, "");
                    break;
                }
            } catch {
                break;
            }
        }
    }
    // 插件数据还没初始化时，退一步看词库目录。只有唯一一个授权目录时才敢直接采用，
    // 多个账号共用数据时必须由 prepare() 按 selfId 认领，不能在这里抢第一个。
    if (!out.aiqq) {
        const authed = findAuthedVocabDirs(runtimeDir);
        if (authed.length === 1) out.aiqq = authed[0];
    }
    return out;
}

export class McifHost {
    constructor(opts) {
        this.botId = opts.botId;
        this.qq = String(opts.qq ?? "");
        this.selfId = String(opts.selfId ?? ""); // 框架里这个 bot 自己的账号 ID
        this.dll = opts.dll;
        this.masterExe = opts.masterExe;
        this.runtimeRoot = opts.runtimeRoot;
        this.onSend = opts.onSend ?? (() => {});
        this.onLog = opts.onLog ?? (() => {});
        // 显式给的固定映射（默认不用；桥只做转发，不定义谁是谁）
        this.fixed = opts.fixed ?? {};

        this.dir = opts.runtimeDir
            ? String(opts.runtimeDir)
            : path.join(this.runtimeRoot, this.botId);
        // 萌尘插件按宿主 exe 所在目录找 插件数据/溯光词库，所以运行目录里必须有 LiveHost 入口。
        // 用硬链接指向 bridge/mc，不复制文件内容，也不额外占空间。
        this.exe = path.join(this.dir, "LiveHost.exe");
        // 所有账号共用 app/idmap.json；文件里按 AIQQ 分组，等 prepare 解析出号码后再挂载
        this.idmapFile = opts.idmapFile
            ? String(opts.idmapFile)
            : path.join(this.runtimeRoot ?? this.dir, "idmap.json");
        this.idmap = null;
        this.proc = null;
        this.ready = false;
        this.chain = Promise.resolve(); // 串行队列：DLL 不是线程安全的
    }

    // 运行目录只放数据；宿主入口用硬链接指向 bridge/mc 的母版（不复制内容）
    prepare() {
        fs.mkdirSync(this.dir, { recursive: true });
        const master = path.resolve(String(this.masterExe));
        if (this.exe !== master) {
            let need = !fs.existsSync(this.exe);
            try {
                need = need || fs.statSync(this.exe).size !== fs.statSync(master).size;
            } catch {
                need = true;
            }
            if (need) {
                try {
                    if (fs.existsSync(this.exe)) fs.unlinkSync(this.exe);
                    fs.linkSync(master, this.exe);
                } catch {
                    // 文件系统不支持硬链接时退回复制，保证插件仍能找到宿主入口
                    fs.copyFileSync(master, this.exe);
                }
            }
        }
        if (!fs.existsSync(this.exe)) {
            throw new Error(`[mc] 找不到宿主程序：${this.exe}`);
        }

        // 机器人号优先级：显式 qq > 纯数字 selfId > 授权词库号 > selfId 编码 > 已有分节 > 插件配置 > 兜底哈希。
        // 关键：多个账号共用 app 目录时，授权目录必须按 bot 认领，不能每个账号都拿第一个。
        const ini = readPluginIni(this.dir);
        const numericSelf = this.selfId && /^-?\d+$/.test(this.selfId) ? this.selfId : "";
        const derivedFromSelf = numericSelf || (this.selfId ? hashToNumber("u:" + this.selfId) : "");
        const authedDirs = findAuthedVocabDirs(this.dir);
        const explicit = this.qq && !this.qq.startsWith("hash:") ? this.qq : "";
        // 优先用能证明身份的那个号：显式号 > 纯数字 selfId > selfId 哈希精确命中 > 本账号已有 AIQQ。
        const preferredAuthed = authedDirs.includes(explicit)
            ? explicit
            : authedDirs.includes(numericSelf)
              ? numericSelf
              : authedDirs.includes(derivedFromSelf)
                ? derivedFromSelf
                : "";
        // 如果最终用的是显式号/纯数字 selfId，且它们没有对应授权目录，就不要占着别人的授权目录
        const needsOtherAuthed = explicit
            ? !authedDirs.includes(explicit)
            : numericSelf
              ? !authedDirs.includes(numericSelf)
              : false;
        const authedDir = needsOtherAuthed
            ? ""
            : claimAuthedDir(this.dir, this.botId, authedDirs, preferredAuthed);
        const resolved =
            explicit ||
            numericSelf ||
            authedDir ||
            derivedFromSelf ||
            ini.aiqq ||
            "";
        if (resolved) {
            this.aiqq = String(resolved);
            const authOtherThanSelf =
                authedDir && authedDir === this.aiqq && derivedFromSelf && derivedFromSelf !== this.aiqq;
            if (authOtherThanSelf && derivedFromSelf) {
                this.onLog(
                    `沿用已授权的机器人号 ${this.aiqq}（若改用 selfId 编码的 ${derivedFromSelf} 会变成未授权）`,
                );
            }
        } else {
            this.aiqq = hashToNumber("bot:" + this.botId);
            this.onLog(`没有 selfId 也没有插件配置，暂用哈希号 ${this.aiqq}`);
        }
        this.pluginOwnerNumber = String(ini.ownerQQ ?? "");
        if (!this.qq) this.qq = this.aiqq;

        this.idmap = new IdMap(this.idmapFile, this.aiqq);
        this.idmap.save();

        for (const [k, v] of Object.entries(this.fixed)) {
            const [scene, id] = k.split(":"); // "group:10001" / "user:some_id"
            this.idmap.setFixed(scene, id, v);
        }

        this.autoOpened = ensureAutoOpen(this.dir);
    }


    async start() {
        this.prepare();
        this.proc = spawn(this.exe, ["--plugin", this.dll, "--qq", this.qq], {
            cwd: this.dir,
            stdio: ["pipe", "pipe", "pipe"],
            windowsHide: true,
        });
        const rl = createInterface({ input: this.proc.stdout });
        rl.on("line", (line) => this._onLine(line));
        // 插件往 stderr 打的「API>> 取群列表」是 GBK：易语言 DLL 直接写句柄，不走宿主的 UTF-8 设置。
        // 这里用 GBK 解码，并按行缓存——一次 chunk 可能截断半行，甚至劈开一个汉字的两个字节。
        let stderrDecoder;
        try {
            stderrDecoder = new TextDecoder("gbk");
        } catch {
            stderrDecoder = new TextDecoder("utf-8");
        }
        let stderrBuf = "";
        this.proc.stderr.on("data", (buf) => {
            stderrBuf += stderrDecoder.decode(buf, { stream: true });
            let idx;
            while ((idx = stderrBuf.indexOf("\n")) >= 0) {
                const line = stderrBuf.slice(0, idx).replace(/\r$/, "");
                stderrBuf = stderrBuf.slice(idx + 1);
                if (line.startsWith("API>> ")) this.onLog("api:" + line.slice(6));
            }
        });
        this.proc.on("exit", (code) => {
            this.ready = false;
            this.onLog(`宿主进程退出 code=${code}（bot=${this.botId}）`);
        });

        await new Promise((resolve, reject) => {
            const timer = setTimeout(() => reject(new Error(`[mcif] ${this.botId} 宿主 15s 未就绪`)), 15000);
            this._onReady = () => {
                clearTimeout(timer);
                resolve();
            };
        });
    }

    _onLine(line) {
        let msg;
        try {
            msg = JSON.parse(line);
        } catch {
            return;
        }
        switch (msg.type) {
            case "ready":
                this.ready = true;
                this.plugin = { name: msg.name, desc: msg.desc };
                this._onReady?.();
                break;
            case "log":
                this.onLog(msg.msg);
                break;
            case "send_group":
                this.onSend({ scene: "group", number: msg.group, text: msg.msg });
                break;
            case "send_private":
                this.onSend({ scene: "private", number: msg.user, text: msg.msg });
                break;
            case "send_temp":
                this.onSend({ scene: "private", number: msg.user, group: msg.group, text: msg.msg });
                break;
            default:
                break;
        }
    }

    // 入站：框架事件 → onGroupMsg / onFriendMsg
    push(kind, payload) {
        if (!this.proc || this.proc.killed) return Promise.resolve();
        const line = JSON.stringify({ cmd: kind, ...payload });
        if (process.env.MCIF_DEBUG) console.log("  [in]", line);
        this.chain = this.chain.then(
            () =>
                new Promise((resolve) => {
                    this.proc.stdin.write(line + "\n", () => resolve());
                }),
        );
        return this.chain;
    }

    async stop() {
        if (!this.proc || this.proc.killed) return;
        try {
            this.proc.stdin.write('{"exit":1}\n');
        } catch {
            /* ignore */
        }
        const p = this.proc;
        this.proc = null;
        await new Promise((resolve) => {
            const t = setTimeout(() => {
                try {
                    p.kill();
                } catch {
                    /* ignore */
                }
                resolve();
            }, 3000);
            p.on("exit", () => {
                clearTimeout(t);
                resolve();
            });
        });
    }
}
