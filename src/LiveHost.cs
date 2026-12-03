using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace ApiTableGen
{
    internal static class LiveHost
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern IntPtr LoadLibraryA(string name);
        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern IntPtr GetProcAddress(IntPtr h, string name);
        [DllImport("kernel32.dll")]
        private static extern IntPtr VirtualAlloc(IntPtr addr, UIntPtr size, uint type, uint protect);

        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private delegate void FnInit(IntPtr pName, IntPtr pDesc, [MarshalAs(UnmanagedType.LPStr)] string apidata);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate void FnVoid();
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr FnStr0();
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr FnStr1([MarshalAs(UnmanagedType.LPStr)] string a);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr FnSend3(long a, [MarshalAs(UnmanagedType.LPStr)] string b, long c);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr FnSend2(long a, [MarshalAs(UnmanagedType.LPStr)] string b);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int FnTemp(long a, long b, [MarshalAs(UnmanagedType.LPStr)] string c);

        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private delegate int FnGroupMsg(long qqId, long fromGroup, long fromQq, long fromRandom, long fromRecvTime,
            int fromReq, int authority, [MarshalAs(UnmanagedType.LPStr)] string fromCard,
            [MarshalAs(UnmanagedType.LPStr)] string fromTitle, [MarshalAs(UnmanagedType.LPStr)] string fromGroupName,
            [MarshalAs(UnmanagedType.LPStr)] string msg);
        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private delegate int FnFriendMsg(long qqId, long fromQq, long fromGroup, long fromRecvTime, long fromSeq,
            int msgType, int subMsgType, int subTempMsgType, int fromReq,
            [MarshalAs(UnmanagedType.LPStr)] string fromCard, [MarshalAs(UnmanagedType.LPStr)] string chatToken,
            [MarshalAs(UnmanagedType.LPStr)] string msg);

        // 机器人号和昵称不设默认值：宿主是通用工具，写死任何号码都会把别人的账号
        // 当成默认身份，调用方必须自己给。
        private static string sBotQQ = "";
        private static string sBotNick = "";
        private static readonly List<IntPtr> sKeep = new List<IntPtr>();
        // 设置模式：插件窗口起来后可能顺手发上线提醒/定时消息。
        // 这个开关把「发送」类 API 全部哑掉——照常返回成功，但不往 stdout 写 send_*，
        // 框架那边自然就发不出去。只影响 --setting 进程，正常收发不受影响。
        private static bool sMuteSend;

        private static IntPtr Ret(string s)
        {
            IntPtr p = Marshal.StringToHGlobalAnsi(s == null ? "" : s);
            sKeep.Add(p);
            return p;
        }

        private static StreamWriter sOut;
        private static StreamReader sIn;
        private static void Emit(string json)
        {
            try
            {
                if (sOut == null) sOut = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false));
                sOut.WriteLine(json);
                sOut.Flush();
            }
            catch
            {
                // 没有 stdout 管道（例如直接 --setting 弹窗）时不需要输出
            }
        }

        private static string ReadLine()
        {
            if (sIn == null) sIn = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false));
            return sIn.ReadLine();
        }

        private static string J(string s)
        {
            if (s == null) s = "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        // ---- 真实实现 ----
        private static IntPtr A_GetBotQQ() { return Ret(sBotQQ); }
        private static IntPtr A_GetBotNick() { return Ret(sBotNick); }
        private static IntPtr A_Log(string msg)
        {
            Emit("{\"type\":\"log\",\"msg\":\"" + J(msg) + "\"}");
            return Ret("1");
        }
        private static IntPtr A_Nick(string qq) { return Ret("用户" + qq); }
        private static IntPtr A_GroupName(string g) { return Ret("群" + g); }
        private static IntPtr A_SendGroup(long grp, string msg, long other)
        {
            if (sMuteSend) return Ret("1");
            Emit("{\"type\":\"send_group\",\"group\":" + grp + ",\"msg\":\"" + J(msg) + "\"}");
            return Ret("1");
        }
        private static IntPtr A_SendPrivate(long qq, string msg)
        {
            if (sMuteSend) return Ret("1");
            Emit("{\"type\":\"send_private\",\"user\":" + qq + ",\"msg\":\"" + J(msg) + "\"}");
            return Ret("1");
        }
        private static int A_SendTemp(long grp, long qq, string msg)
        {
            if (sMuteSend) return 1;
            Emit("{\"type\":\"send_temp\",\"group\":" + grp + ",\"user\":" + qq + ",\"msg\":\"" + J(msg) + "\"}");
            return 1;
        }

        private static void Main(string[] args)
        {
            try { Console.InputEncoding = new UTF8Encoding(false); } catch { }
            try { Console.OutputEncoding = new UTF8Encoding(false); } catch { }

            string plugin = null;
            bool setting = false;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--plugin" && i + 1 < args.Length) plugin = args[i + 1];
                else if (args[i] == "--qq" && i + 1 < args.Length) sBotQQ = args[i + 1];
                else if (args[i] == "--nick" && i + 1 < args.Length) sBotNick = args[i + 1];
                else if (args[i] == "--setting") setting = true;
            }
            if (plugin == null) { Console.Error.WriteLine("用法: LiveHost.exe --plugin <dll> --qq <机器人QQ> [--nick 昵称] [--setting]"); Environment.ExitCode = 2; return; }
            // 事件里的 thisQQ 全靠这个号，缺了会让插件把消息算到号 0 上
            long selfQQ;
            if (sBotQQ.Length == 0 || !long.TryParse(sBotQQ, out selfQQ))
            {
                Console.Error.WriteLine("--qq 必填，且必须是纯数字的机器人号");
                Environment.ExitCode = 2;
                return;
            }

            Dictionary<string, Delegate> table = ApiTable.Build();
            FnStr0 botQQ = A_GetBotQQ, botNick = A_GetBotNick;
            FnStr1 log = A_Log, nick = A_Nick, gname = A_GroupName;
            FnSend3 sg = A_SendGroup;
            FnSend2 sp = A_SendPrivate;
            FnTemp st = A_SendTemp;

            table["取框架QQ"] = botQQ;
            table["取账号昵称"] = botNick;
            table["输出日志"] = log;
            table["取昵称"] = nick;
            table["取群名称"] = gname;
            table["发送群消息"] = sg;
            table["发送群消息_纯文本"] = sg;
            table["发送好友消息"] = sp;
            table["发送好友消息_纯文本"] = sp;
            table["发送群临时消息"] = st;

            StringBuilder sb = new StringBuilder("{");
            bool first = true;
            foreach (KeyValuePair<string, Delegate> kv in table)
            {
                if (!first) sb.Append(',');
                sb.Append('"').Append(kv.Key).Append("\":").Append(Marshal.GetFunctionPointerForDelegate(kv.Value).ToInt64());
                first = false;
            }
            sb.Append('}');
            string json = sb.ToString();

            IntPtr nameBuf = VirtualAlloc(IntPtr.Zero, (UIntPtr)512, 0x3000, 0x04);
            IntPtr descBuf = VirtualAlloc(IntPtr.Zero, (UIntPtr)1024, 0x3000, 0x04);
            IntPtr h = LoadLibraryA(plugin);
            if (h == IntPtr.Zero) { Emit("{\"type\":\"error\",\"msg\":\"LoadLibrary 失败\"}"); Environment.ExitCode = 3; return; }
            IntPtr pInit = GetProcAddress(h, "Init");
            if (pInit == IntPtr.Zero) { Emit("{\"type\":\"error\",\"msg\":\"无 Init 导出\"}"); Environment.ExitCode = 4; return; }

            ((FnInit)Marshal.GetDelegateForFunctionPointer(pInit, typeof(FnInit)))(nameBuf, descBuf, json);
            byte[] nb = new byte[256], db = new byte[512];
            Marshal.Copy(nameBuf, nb, 0, 256); Marshal.Copy(descBuf, db, 0, 512);
            string pname = Encoding.Default.GetString(nb).TrimEnd('\0');
            string pdesc = Encoding.Default.GetString(db).TrimEnd('\0');

            // 插件设置：Init → Enable → Setting（插件自己的设置窗口）→ Disable/Uninit。
            // 必须先 Enable：部分插件（桃乐丝）的窗口是在 Enable 里才载入的，
            // 直接调 Setting 会抛易语言「修改组件属性时发现指定窗口尚未载入」。
            // Enable 可能带出上线提醒/定时器，所以整个 setting 进程把发送类 API 哑掉（sMuteSend），
            // 插件以为发过了，实际不会发到群里。
            if (setting)
            {
                IntPtr pSetting = GetProcAddress(h, "Setting");
                if (pSetting == IntPtr.Zero)
                {
                    Emit("{\"type\":\"error\",\"msg\":\"插件没有 Setting 导出\"}");
                    Environment.ExitCode = 5;
                    return;
                }
                sMuteSend = true;
                IntPtr pEnableSetting = GetProcAddress(h, "Enable");
                if (pEnableSetting != IntPtr.Zero)
                {
                    try
                    {
                        ((FnVoid)Marshal.GetDelegateForFunctionPointer(pEnableSetting, typeof(FnVoid)))();
                    }
                    catch (Exception ex)
                    {
                        // Enable 失败也要继续试 Setting：有的插件 Enable 依赖会话，窗口未必受影响
                        Emit("{\"type\":\"log\",\"msg\":\"[setting] Enable 异常：" + J(ex.Message) + "\"}");
                    }
                }
                try
                {
                    ((FnVoid)Marshal.GetDelegateForFunctionPointer(pSetting, typeof(FnVoid)))();
                }
                catch (Exception ex)
                {
                    Emit("{\"type\":\"error\",\"msg\":\"Setting 调用失败: " + J(ex.Message) + "\"}");
                    Environment.ExitCode = 6;
                }
                IntPtr pDisSetting = GetProcAddress(h, "Disable");
                if (pDisSetting != IntPtr.Zero) try { ((FnVoid)Marshal.GetDelegateForFunctionPointer(pDisSetting, typeof(FnVoid)))(); } catch { }
                IntPtr pUn0 = GetProcAddress(h, "Uninit");
                if (pUn0 != IntPtr.Zero) try { ((FnVoid)Marshal.GetDelegateForFunctionPointer(pUn0, typeof(FnVoid)))(); } catch { }
                return;
            }

            IntPtr pEnable = GetProcAddress(h, "Enable");
            if (pEnable != IntPtr.Zero) ((FnVoid)Marshal.GetDelegateForFunctionPointer(pEnable, typeof(FnVoid)))();

            Emit("{\"type\":\"ready\",\"name\":\"" + J(pname) + "\",\"desc\":\"" + J(pdesc) + "\"}");

            IntPtr pG = GetProcAddress(h, "onGroupMsg");
            IntPtr pF = GetProcAddress(h, "onFriendMsg");
            FnGroupMsg g = pG == IntPtr.Zero ? null : (FnGroupMsg)Marshal.GetDelegateForFunctionPointer(pG, typeof(FnGroupMsg));
            FnFriendMsg f = pF == IntPtr.Zero ? null : (FnFriendMsg)Marshal.GetDelegateForFunctionPointer(pF, typeof(FnFriendMsg));

            string line;
            long seq = 1000;
            while ((line = ReadLine()) != null)
            {
                line = line.Trim();
                if (line.Length == 0) continue;
                if (line.Contains("\"exit\"")) break;
                string msg = Extract(line, "msg");
                long grp = 0, usr = 0, rnd = 0;
                long.TryParse(Extract(line, "group"), out grp);
                long.TryParse(Extract(line, "user"), out usr);
                long.TryParse(Extract(line, "random"), out rnd);
                string nick2 = Extract(line, "card");
                seq++;
                if (rnd == 0) rnd = seq;
                int ret;
                if (line.Contains("\"private\"")) ret = f == null ? -1 : f(selfQQ, usr, 0L, Now(), seq, 166, 0, 0, (int)seq, nick2 == "" ? "用户" : nick2, "", msg);
                else ret = g == null ? -1 : g(selfQQ, grp, usr, rnd, Now(), (int)seq, 0, nick2 == "" ? "用户" : nick2, "", "群" + grp, msg);
                Emit("{\"type\":\"processed\",\"ret\":" + ret + "}");
            }

            IntPtr pDis = GetProcAddress(h, "Disable");
            IntPtr pUn = GetProcAddress(h, "Uninit");
            if (pDis != IntPtr.Zero) try { ((FnVoid)Marshal.GetDelegateForFunctionPointer(pDis, typeof(FnVoid)))(); } catch { }
            if (pUn != IntPtr.Zero) try { ((FnVoid)Marshal.GetDelegateForFunctionPointer(pUn, typeof(FnVoid)))(); } catch { }
        }

        private static long Now() { return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds; }

        private static string Extract(string json, string key)
        {
            string tok = "\"" + key + "\":";
            int i = json.IndexOf(tok, StringComparison.Ordinal);
            if (i < 0) return "";
            i += tok.Length;
            bool q = i < json.Length && json[i] == '"';
            if (q) i++;
            int s = i;
            while (i < json.Length)
            {
                char c = json[i];
                if (q) { if (c == '\\') { i += 2; continue; } if (c == '"') break; }
                else if (c == ',' || c == '}') break;
                i++;
            }
            return json.Substring(s, i - s);
        }
    }
}
