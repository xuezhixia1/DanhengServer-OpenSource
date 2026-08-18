using EggLink.DanhengServer.Database.Friend;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketGetFriendDevelopmentInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetFriendDevelopmentInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetFriendDevelopmentInfoScRsp(Retcode code) : base(CmdIds.GetFriendDevelopmentInfoScRsp)
    {
        var proto = new GetFriendDevelopmentInfoScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>GetFriendDevelopmentInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetFriendDevelopmentInfoScRsp(FriendRecordData data) : base(CmdIds.GetFriendDevelopmentInfoScRsp)
    {
        foreach (var friendDevelopmentInfoPb in data.DevelopmentInfos.ToArray())
            if (Extensions.GetUnixSec() - friendDevelopmentInfoPb.Time >=
                TimeSpan.TicksPerDay * 7 / TimeSpan.TicksPerSecond)
                data.DevelopmentInfos.Remove(friendDevelopmentInfoPb);

        var proto = new GetFriendDevelopmentInfoScRsp
        {
            DevelopmentList = { data.DevelopmentInfos.Select(x => x.ToProto()) },
            Uid = (uint)data.Uid
        };

        SetData(proto);
    }
}