using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketSyncRogueFinishScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncRogueFinishScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueFinishScNotify(RogueFinishInfo info) : base(CmdIds.SyncRogueFinishScNotify)
    {
        var proto = new SyncRogueFinishScNotify
        {
            RogueFinishInfo = info
        };

        SetData(proto);
    }
}