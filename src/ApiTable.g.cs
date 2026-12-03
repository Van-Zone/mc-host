using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace ApiTableGen
{
  public static class ApiTable
  {
    internal static void LogApi(string name)
    {
      Console.Error.WriteLine("API>> " + name);
      Console.Error.Flush();
    }
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr OutputLog(string p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr SendPrivateMsg(long p0, string p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr SendGroupMsg(long p0, string p1, long p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr UploadImage(long p0, byte[] p1, int p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int SendGroupTempMsg(long p0, long p1, string p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr SendConsultMsg(long p0, string p1, string p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr AddGroup(string p0, string p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr GetRobotQQNick();
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void GetPskey(ref IntPtr p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int GetFriendInfo(ref IntPtr p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int GetGroupMemberInfo(string p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr GetGroupMemberList(string p0, string p1, ref string p2, ref string p3, ref int p4, ref string p5);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetGroupInfo_JL(long p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr GetGroupAdmin(long p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool DelGroupMember(long p0, long p1, bool p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool MuteGroupMember(long p0, long p1, int p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool MuteGroup(long p0, int p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool OutGroup(string p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate long IsMute(long p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void GroupVerificationEvent(long p0, long p1, long p2, int p3, int p4, string p5);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void FriendVerificationEvent(long p0, long p1, int p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void QQLike(string p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool SlectFriendInfo(long p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr Audio2TXT(string p0, string p1, int p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void SetOlineStatus(int p0, int p1, int p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void PushGroupMsg(IntPtr p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void PushFriendMsg(IntPtr p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void PushOtherMsg(IntPtr p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool IsOpenQQConsult(string p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr WithdrawGroupMsg(long p0, long p1, long p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr WithdrawFriendMsg(long p0, long p1, long p2, long p3);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr ShareMusic(int p0, long p1, string p2, string p3, string p4, string p5, string p6, string p7);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void CallFriendTelPhone(long p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void RejectTelPhone(long p0, long p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void AcceptTelPhone(string p0, int p1, long p2, string p3);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int SetGroupMemberName(long p0, long p1, string p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int UploadAvatar(byte[] p0, int p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool ModifyInfo(string p0, int p1, int p2, int p3, int p4, int p5, string p6, string p7, string p8, string p9, string p10, string p11, string p12, string p13);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool Poke(long p0, long p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr ForwardMsg(IntPtr p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool UploadGraffiti(IntPtr p0, float p1, int p2, int p3, ref string p4, ref string p5);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void TXT2Audio(string p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void TXT2Audio1(string p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr GetAudioDownAddr(string p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool BatchDelMemberQQ(long p0, IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void GroupSignin(string p0, string p1, string p2, string p3, byte[] p4, int p5, int p6, string p7);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool UploadGroupFile(long p0, string p1, string p2, byte[] p3, int p4);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool UploadFirendFile(long p0, string p1, byte[] p2, int p3);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr GetGroupFileAddr(long p0, string p1, string p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr GetGroupVideoAddr(long p0, long p1, string p2, string p3);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int GetLaveAtCount(long p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr SecretApi(int p0, long p1, long p2, long p3, int p4, int p5, int p6, string p7, string p8, string p9);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool IsFriend(long p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr UploadChannelImage(long p0, long p1, byte[] p2, int p3);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetChannelGroup(long p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int SetChannelIdentity(long p0, long p1, long p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int GetChannelMemberQQinfo(long p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int GetChannelID();
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetOtherChannelInfo(long p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetSonChannelInfo(long p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetChannelLiveRoomInfo(long p0, ref IntPtr p1);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetChannelLiveRoomInfo1(long p0, long p1, ref IntPtr p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr SendChannelMsg(long p0, long p1, string p2, long p3);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void CullGuildMember(long p0, long p1, bool p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetGuild_Live_Info(long p0, string p1, ref IntPtr p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetGuidlist(ref IntPtr p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetChirldGuidlist(long p0, long p1, ref IntPtr p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool CreateGuidPrivateInfo(long p0, long p1, ref IntPtr p2);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate void GetGuidPush(long p0);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate bool GetGuild_Live_Info1(long p0, string p1, ref IntPtr[] p2);

    private static IntPtr Stub_000(string p0)
    {
      ApiTable.LogApi("输出日志");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_001(long p0, string p1)
    {
      ApiTable.LogApi("发送好友消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_002(long p0, string p1, long p2)
    {
      ApiTable.LogApi("发送群消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_003(long p0, string p1)
    {
      ApiTable.LogApi("发送好友消息_纯文本");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_004(long p0, string p1, long p2)
    {
      ApiTable.LogApi("发送群消息_纯文本");
      return IntPtr.Zero;
    }
    private static int Stub_005(long p0, long p1, string p2)
    {
      ApiTable.LogApi("发送群临时消息");
      return 0;
    }
    private static IntPtr Stub_006(long p0, string p1, string p2)
    {
      ApiTable.LogApi("发送咨询消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_007(long p0, string p1)
    {
      ApiTable.LogApi("添加好友");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_008(string p0, string p1)
    {
      ApiTable.LogApi("添加群");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_009(string p0)
    {
      ApiTable.LogApi("删除好友");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_010(long p0, string p1)
    {
      ApiTable.LogApi("发送好友json消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_011(long p0, string p1)
    {
      ApiTable.LogApi("发送群json消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_012(string p0)
    {
      ApiTable.LogApi("取昵称");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_013()
    {
      ApiTable.LogApi("取账号昵称");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_014(string p0)
    {
      ApiTable.LogApi("取群名称");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_015()
    {
      ApiTable.LogApi("获取skey");
      return IntPtr.Zero;
    }
    private static void Stub_016(ref IntPtr p0)
    {
      ApiTable.LogApi("获取pskey");
    }
    private static IntPtr Stub_017()
    {
      ApiTable.LogApi("获取clientkey");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_018()
    {
      ApiTable.LogApi("取框架QQ");
      return IntPtr.Zero;
    }
    private static int Stub_019(ref IntPtr p0)
    {
      ApiTable.LogApi("取好友列表");
      return 0;
    }
    private static int Stub_020(ref IntPtr p0)
    {
      ApiTable.LogApi("取群列表");
      return 0;
    }
    private static int Stub_021(string p0, ref IntPtr p1)
    {
      ApiTable.LogApi("取群成员列表");
      return 0;
    }
    private static IntPtr Stub_022(string p0, string p1, ref string p2, ref string p3, ref int p4, ref string p5)
    {
      ApiTable.LogApi("取群成员名片");
      return IntPtr.Zero;
    }
    private static bool Stub_023(long p0, ref IntPtr p1)
    {
      ApiTable.LogApi("取群简略信息");
      return false;
    }
    private static IntPtr Stub_024(long p0)
    {
      ApiTable.LogApi("取管理层列表");
      return IntPtr.Zero;
    }
    private static bool Stub_025(long p0, long p1, bool p2)
    {
      ApiTable.LogApi("删除群成员");
      return false;
    }
    private static bool Stub_026(long p0, long p1, int p2)
    {
      ApiTable.LogApi("禁言群成员");
      return false;
    }
    private static bool Stub_027(long p0, int p1)
    {
      ApiTable.LogApi("全群禁言");
      return false;
    }
    private static bool Stub_028(string p0)
    {
      ApiTable.LogApi("退群");
      return false;
    }
    private static long Stub_029(long p0)
    {
      ApiTable.LogApi("是否被禁言");
      return 0L;
    }
    private static void Stub_030(long p0, long p1, long p2, int p3, int p4, string p5)
    {
      ApiTable.LogApi("处理群验证事件");
    }
    private static void Stub_031(long p0, long p1, long p2, int p3, int p4, string p5)
    {
      ApiTable.LogApi("处理好友验证事件");
    }
    private static void Stub_032(string p0)
    {
      ApiTable.LogApi("QQ点赞");
    }
    private static bool Stub_033(long p0, ref IntPtr p1)
    {
      ApiTable.LogApi("查询好友信息");
      return false;
    }
    private static IntPtr Stub_034(long p0, string p1)
    {
      ApiTable.LogApi("发送好友xml消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_035(long p0, string p1)
    {
      ApiTable.LogApi("发送群xml消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_036(string p0, string p1, int p2)
    {
      ApiTable.LogApi("语音转文本");
      return IntPtr.Zero;
    }
    private static void Stub_037(string p0, ref IntPtr p1)
    {
      ApiTable.LogApi("文本转语音");
    }
    private static IntPtr Stub_038(string p0)
    {
      ApiTable.LogApi("取语音下载地址");
      return IntPtr.Zero;
    }
    private static void Stub_039(int p0, int p1, int p2)
    {
      ApiTable.LogApi("设置在线状态");
    }
    private static void Stub_040(IntPtr p0)
    {
      ApiTable.LogApi("推送群消息");
    }
    private static void Stub_041(IntPtr p0)
    {
      ApiTable.LogApi("推送私聊消息");
    }
    private static void Stub_042(IntPtr p0)
    {
      ApiTable.LogApi("推送事件消息");
    }
    private static bool Stub_043(string p0)
    {
      ApiTable.LogApi("是否开通QQ咨");
      return false;
    }
    private static IntPtr Stub_044(long p0, long p1, long p2)
    {
      ApiTable.LogApi("撤回群聊消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_045(long p0, long p1, long p2, long p3)
    {
      ApiTable.LogApi("撤回私聊消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_046(int p0, long p1, string p2, string p3, string p4, string p5, string p6, string p7)
    {
      ApiTable.LogApi("分享音乐");
      return IntPtr.Zero;
    }
    private static void Stub_047(long p0)
    {
      ApiTable.LogApi("打好友电话");
    }
    private static void Stub_048(long p0, long p1)
    {
      ApiTable.LogApi("拒绝好友电话");
    }
    private static void Stub_049(string p0, int p1, long p2, string p3)
    {
      ApiTable.LogApi("接受好友电话");
    }
    private static int Stub_050(long p0, long p1, string p2)
    {
      ApiTable.LogApi("置群成员专属头衔");
      return 0;
    }
    private static bool Stub_051(string p0)
    {
      ApiTable.LogApi("置签名");
      return false;
    }
    private static bool Stub_052(string p0, int p1, int p2, int p3, int p4, int p5, string p6, string p7, string p8, string p9, string p10, string p11, string p12, string p13)
    {
      ApiTable.LogApi("修改资料");
      return false;
    }
    private static bool Stub_053(long p0, long p1)
    {
      ApiTable.LogApi("戳一戳");
      return false;
    }
    private static int Stub_054(long p0, long p1, string p2)
    {
      ApiTable.LogApi("设置群昵称");
      return 0;
    }
    private static IntPtr Stub_055(IntPtr p0)
    {
      ApiTable.LogApi("合并转发消息");
      return IntPtr.Zero;
    }
    private static bool Stub_056(IntPtr p0, float p1, int p2, int p3, ref string p4, ref string p5)
    {
      ApiTable.LogApi("上传涂鸦");
      return false;
    }
    private static IntPtr Stub_057(long p0, byte[] p1, int p2)
    {
      ApiTable.LogApi("上传群图片");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_058(long p0, byte[] p1, int p2)
    {
      ApiTable.LogApi("上传好友图片");
      return IntPtr.Zero;
    }
    private static int Stub_059(byte[] p0, int p1)
    {
      ApiTable.LogApi("上传头像");
      return 0;
    }
    private static IntPtr Stub_060(long p0, byte[] p1, int p2)
    {
      ApiTable.LogApi("上传群语音");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_061(long p0, byte[] p1, int p2)
    {
      ApiTable.LogApi("上传好友语音");
      return IntPtr.Zero;
    }
    private static bool Stub_062(long p0, long p1, bool p2)
    {
      ApiTable.LogApi("设置管理");
      return false;
    }
    private static bool Stub_063(long p0, IntPtr p1)
    {
      ApiTable.LogApi("批量踢人");
      return false;
    }
    private static void Stub_064(string p0, string p1, string p2, string p3, byte[] p4, int p5, int p6, string p7)
    {
      ApiTable.LogApi("群签到");
    }
    private static bool Stub_065(long p0, string p1, string p2, byte[] p3, int p4)
    {
      ApiTable.LogApi("上传群文件");
      return false;
    }
    private static bool Stub_066(long p0, string p1, byte[] p2, int p3)
    {
      ApiTable.LogApi("上传好友文件");
      return false;
    }
    private static bool Stub_067(long p0, string p1, byte[] p2, int p3)
    {
      ApiTable.LogApi("取群文件下载地址");
      return false;
    }
    private static bool Stub_068(long p0, string p1, byte[] p2, int p3)
    {
      ApiTable.LogApi("取好友文件下载地址");
      return false;
    }
    private static IntPtr Stub_069(long p0, long p1, string p2, string p3)
    {
      ApiTable.LogApi("取群视频下载地址");
      return IntPtr.Zero;
    }
    private static bool Stub_070(long p0, string p1, byte[] p2, int p3)
    {
      ApiTable.LogApi("取好友视频下载地址");
      return false;
    }
    private static int Stub_071(long p0)
    {
      ApiTable.LogApi("取群剩余艾特全体次数");
      return 0;
    }
    private static IntPtr Stub_072(long p0, long p1, string p2, long p3)
    {
      ApiTable.LogApi("发送频道消息");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_073(long p0, long p1, byte[] p2, int p3)
    {
      ApiTable.LogApi("上传频道图片");
      return IntPtr.Zero;
    }
    private static bool Stub_074(long p0, ref IntPtr p1)
    {
      ApiTable.LogApi("取频道身份组");
      return false;
    }
    private static int Stub_075(long p0, long p1, long p2)
    {
      ApiTable.LogApi("设置频道身份");
      return 0;
    }
    private static int Stub_076(long p0, long p1, long p2)
    {
      ApiTable.LogApi("取消频道身份");
      return 0;
    }
    private static int Stub_077(long p0, ref IntPtr p1)
    {
      ApiTable.LogApi("获取频道成员信息");
      return 0;
    }
    private static int Stub_078()
    {
      ApiTable.LogApi("取自身频道id");
      return 0;
    }
    private static bool Stub_079(long p0, ref IntPtr p1)
    {
      ApiTable.LogApi("获取对方频道信息");
      return false;
    }
    private static void Stub_080(long p0, long p1, bool p2)
    {
      ApiTable.LogApi("踢出频道成员");
    }
    private static bool Stub_081(long p0, ref IntPtr p1)
    {
      ApiTable.LogApi("获取频道直播间信息");
      return false;
    }
    private static bool Stub_082(long p0, long p1, ref IntPtr p2)
    {
      ApiTable.LogApi("获取频道直播间信息2");
      return false;
    }
    private static bool Stub_083(long p0, string p1, ref IntPtr p2)
    {
      ApiTable.LogApi("获取频道直播信息");
      return false;
    }
    private static bool Stub_084(long p0, ref IntPtr p1)
    {
      ApiTable.LogApi("获取所有子频道");
      return false;
    }
    private static bool Stub_085(ref IntPtr p0)
    {
      ApiTable.LogApi("取频道列表");
      return false;
    }
    private static bool Stub_086(long p0, long p1, ref IntPtr p2)
    {
      ApiTable.LogApi("查询子频道浏览列表");
      return false;
    }
    private static bool Stub_087(long p0, long p1, ref IntPtr p2)
    {
      ApiTable.LogApi("创建频道私信对象");
      return false;
    }
    private static void Stub_088(long p0)
    {
      ApiTable.LogApi("获取频道推送");
    }
    private static IntPtr Stub_089(int p0, long p1, long p2, long p3, int p4, int p5, int p6, string p7, string p8, string p9)
    {
      ApiTable.LogApi("SecretApi");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_090(string p0, string p1)
    {
      ApiTable.LogApi("提取图片文字");
      return IntPtr.Zero;
    }
    private static IntPtr Stub_091(string p0)
    {
      ApiTable.LogApi("上传动态头像");
      return IntPtr.Zero;
    }
    private static bool Stub_092(long p0)
    {
      ApiTable.LogApi("是否为好友");
      return false;
    }

    public static Dictionary<string, Delegate> Build()
    {
      var d = new Dictionary<string, Delegate>();
      d["输出日志"] = new OutputLog(Stub_000);
      d["发送好友消息"] = new SendPrivateMsg(Stub_001);
      d["发送群消息"] = new SendGroupMsg(Stub_002);
      d["发送好友消息_纯文本"] = new SendPrivateMsg(Stub_003);
      d["发送群消息_纯文本"] = new SendGroupMsg(Stub_004);
      d["发送群临时消息"] = new SendGroupTempMsg(Stub_005);
      d["发送咨询消息"] = new SendConsultMsg(Stub_006);
      d["添加好友"] = new SendPrivateMsg(Stub_007);
      d["添加群"] = new AddGroup(Stub_008);
      d["删除好友"] = new OutputLog(Stub_009);
      d["发送好友json消息"] = new SendPrivateMsg(Stub_010);
      d["发送群json消息"] = new SendPrivateMsg(Stub_011);
      d["取昵称"] = new OutputLog(Stub_012);
      d["取账号昵称"] = new GetRobotQQNick(Stub_013);
      d["取群名称"] = new OutputLog(Stub_014);
      d["获取skey"] = new GetRobotQQNick(Stub_015);
      d["获取pskey"] = new GetPskey(Stub_016);
      d["获取clientkey"] = new GetRobotQQNick(Stub_017);
      d["取框架QQ"] = new GetRobotQQNick(Stub_018);
      d["取好友列表"] = new GetFriendInfo(Stub_019);
      d["取群列表"] = new GetFriendInfo(Stub_020);
      d["取群成员列表"] = new GetGroupMemberInfo(Stub_021);
      d["取群成员名片"] = new GetGroupMemberList(Stub_022);
      d["取群简略信息"] = new GetGroupInfo_JL(Stub_023);
      d["取管理层列表"] = new GetGroupAdmin(Stub_024);
      d["删除群成员"] = new DelGroupMember(Stub_025);
      d["禁言群成员"] = new MuteGroupMember(Stub_026);
      d["全群禁言"] = new MuteGroup(Stub_027);
      d["退群"] = new OutGroup(Stub_028);
      d["是否被禁言"] = new IsMute(Stub_029);
      d["处理群验证事件"] = new GroupVerificationEvent(Stub_030);
      d["处理好友验证事件"] = new GroupVerificationEvent(Stub_031);
      d["QQ点赞"] = new QQLike(Stub_032);
      d["查询好友信息"] = new SlectFriendInfo(Stub_033);
      d["发送好友xml消息"] = new SendPrivateMsg(Stub_034);
      d["发送群xml消息"] = new SendPrivateMsg(Stub_035);
      d["语音转文本"] = new Audio2TXT(Stub_036);
      d["文本转语音"] = new TXT2Audio(Stub_037);
      d["取语音下载地址"] = new GetAudioDownAddr(Stub_038);
      d["设置在线状态"] = new SetOlineStatus(Stub_039);
      d["推送群消息"] = new PushGroupMsg(Stub_040);
      d["推送私聊消息"] = new PushFriendMsg(Stub_041);
      d["推送事件消息"] = new PushOtherMsg(Stub_042);
      d["是否开通QQ咨"] = new IsOpenQQConsult(Stub_043);
      d["撤回群聊消息"] = new WithdrawGroupMsg(Stub_044);
      d["撤回私聊消息"] = new WithdrawFriendMsg(Stub_045);
      d["分享音乐"] = new ShareMusic(Stub_046);
      d["打好友电话"] = new CallFriendTelPhone(Stub_047);
      d["拒绝好友电话"] = new RejectTelPhone(Stub_048);
      d["接受好友电话"] = new AcceptTelPhone(Stub_049);
      d["置群成员专属头衔"] = new SetGroupMemberName(Stub_050);
      d["置签名"] = new IsOpenQQConsult(Stub_051);
      d["修改资料"] = new ModifyInfo(Stub_052);
      d["戳一戳"] = new Poke(Stub_053);
      d["设置群昵称"] = new SetGroupMemberName(Stub_054);
      d["合并转发消息"] = new ForwardMsg(Stub_055);
      d["上传涂鸦"] = new UploadGraffiti(Stub_056);
      d["上传群图片"] = new UploadImage(Stub_057);
      d["上传好友图片"] = new UploadImage(Stub_058);
      d["上传头像"] = new UploadAvatar(Stub_059);
      d["上传群语音"] = new UploadImage(Stub_060);
      d["上传好友语音"] = new UploadImage(Stub_061);
      d["设置管理"] = new DelGroupMember(Stub_062);
      d["批量踢人"] = new BatchDelMemberQQ(Stub_063);
      d["群签到"] = new GroupSignin(Stub_064);
      d["上传群文件"] = new UploadGroupFile(Stub_065);
      d["上传好友文件"] = new UploadFirendFile(Stub_066);
      d["取群文件下载地址"] = new UploadFirendFile(Stub_067);
      d["取好友文件下载地址"] = new UploadFirendFile(Stub_068);
      d["取群视频下载地址"] = new GetGroupVideoAddr(Stub_069);
      d["取好友视频下载地址"] = new UploadFirendFile(Stub_070);
      d["取群剩余艾特全体次数"] = new GetLaveAtCount(Stub_071);
      d["发送频道消息"] = new SendChannelMsg(Stub_072);
      d["上传频道图片"] = new UploadChannelImage(Stub_073);
      d["取频道身份组"] = new GetChannelGroup(Stub_074);
      d["设置频道身份"] = new SetChannelIdentity(Stub_075);
      d["取消频道身份"] = new SetChannelIdentity(Stub_076);
      d["获取频道成员信息"] = new GetChannelMemberQQinfo(Stub_077);
      d["取自身频道id"] = new GetChannelID(Stub_078);
      d["获取对方频道信息"] = new GetOtherChannelInfo(Stub_079);
      d["踢出频道成员"] = new CullGuildMember(Stub_080);
      d["获取频道直播间信息"] = new GetChannelLiveRoomInfo(Stub_081);
      d["获取频道直播间信息2"] = new GetChannelLiveRoomInfo1(Stub_082);
      d["获取频道直播信息"] = new GetGuild_Live_Info(Stub_083);
      d["获取所有子频道"] = new GetSonChannelInfo(Stub_084);
      d["取频道列表"] = new GetGuidlist(Stub_085);
      d["查询子频道浏览列表"] = new GetChirldGuidlist(Stub_086);
      d["创建频道私信对象"] = new CreateGuidPrivateInfo(Stub_087);
      d["获取频道推送"] = new GetGuidPush(Stub_088);
      d["SecretApi"] = new SecretApi(Stub_089);
      d["提取图片文字"] = new AddGroup(Stub_090);
      d["上传动态头像"] = new OutputLog(Stub_091);
      d["是否为好友"] = new IsFriend(Stub_092);
      return d;
    }
  }
}

