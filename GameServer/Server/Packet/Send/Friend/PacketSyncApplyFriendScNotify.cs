using EggLink.DanhengServer.Database.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketSyncApplyFriendScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncApplyFriendScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncApplyFriendScNotify(PlayerData player) : base(CmdIds.SyncApplyFriendScNotify)
    {
        var proto = new SyncApplyFriendScNotify
        {
            ApplyInfo = new FriendApplyInfo
            {
                ApplyTime = Extensions.GetUnixSec(),
                PlayerInfo = player.ToSimpleProto(FriendOnlineStatus.Online)
            }
        };

        SetData(proto);
    }
}