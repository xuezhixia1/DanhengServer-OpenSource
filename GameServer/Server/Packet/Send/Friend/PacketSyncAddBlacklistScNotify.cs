using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketSyncAddBlacklistScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncAddBlacklistScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncAddBlacklistScNotify(int uid)
        : base(CmdIds.SyncAddBlacklistScNotify)
    {
        var proto = new SyncAddBlacklistScNotify
        {
            Uid = (uint)uid
        };

        SetData(proto);
    }
}