using EggLink.DanhengServer.Database.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketSearchPlayerScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SearchPlayerScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSearchPlayerScRsp() : base(CmdIds.SearchPlayerScRsp)
    {
        var proto = new SearchPlayerScRsp
        {
            Retcode = 3612
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>SearchPlayerScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSearchPlayerScRsp(List<PlayerData> data) : base(CmdIds.SearchPlayerScRsp)
    {
        var proto = new SearchPlayerScRsp();

        proto.ResultUidList.AddRange(data.Select(x => (uint)x.Uid));
        proto.SimpleInfoList.AddRange(data.Select(x => x.ToSimpleProto(FriendOnlineStatus.Online)));

        SetData(proto);
    }
}