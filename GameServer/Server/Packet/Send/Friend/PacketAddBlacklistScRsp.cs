using EggLink.DanhengServer.Database.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketAddBlacklistScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>AddBlacklistScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketAddBlacklistScRsp() : base(CmdIds.AddBlacklistScRsp)
    {
        var proto = new AddBlacklistScRsp();

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>AddBlacklistScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketAddBlacklistScRsp(PlayerData player) : base(CmdIds.AddBlacklistScRsp)
    {
        var status = Listener.GetActiveConnection(player.Uid) == null
            ? FriendOnlineStatus.Offline
            : FriendOnlineStatus.Online;

        var proto = new AddBlacklistScRsp
        {
            BlackInfo = player.ToSimpleProto(status)
        };

        SetData(proto);
    }
}