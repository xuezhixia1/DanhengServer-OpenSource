using EggLink.DanhengServer.Database.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketHandleFriendScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>HandleFriendScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketHandleFriendScRsp(uint uid, bool isAccept) : base(CmdIds.HandleFriendScRsp)
    {
        var proto = new HandleFriendScRsp
        {
            Uid = uid,
            IsAccept = isAccept
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>HandleFriendScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketHandleFriendScRsp(uint uid, bool isAccept, PlayerData playerData) : base(CmdIds.HandleFriendScRsp)
    {
        var status = Listener.GetActiveConnection((int)uid) == null
            ? FriendOnlineStatus.Offline
            : FriendOnlineStatus.Online;
        var proto = new HandleFriendScRsp
        {
            Uid = uid,
            IsAccept = isAccept,
            FriendInfo = new FriendSimpleInfo
            {
                PlayerInfo = playerData.ToSimpleProto(status)
            }
        };

        SetData(proto);
    }
}