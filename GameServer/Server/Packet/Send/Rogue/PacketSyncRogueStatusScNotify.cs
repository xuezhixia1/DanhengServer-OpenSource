using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketSyncRogueStatusScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncRogueStatusScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueStatusScNotify(RogueStatus status) : base(CmdIds.SyncRogueStatusScNotify)
    {
        var proto = new SyncRogueStatusScNotify
        {
            Status = status
        };

        SetData(proto);
    }
}