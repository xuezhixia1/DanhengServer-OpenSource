using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketSyncRogueExploreWinScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncRogueExploreWinScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueExploreWinScNotify() : base(CmdIds.SyncRogueExploreWinScNotify)
    {
        var proto = new SyncRogueExploreWinScNotify
        {
            IsExploreWin = true
        };

        SetData(proto);
    }
}