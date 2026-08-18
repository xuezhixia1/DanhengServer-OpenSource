using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketSyncDeleteFriendScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncDeleteFriendScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncDeleteFriendScNotify(int uid)
        : base(CmdIds.SyncDeleteFriendScNotify)
    {
        var proto = new SyncDeleteFriendScNotify
        {
            Uid = (uint)uid
        };

        SetData(proto);
    }
}