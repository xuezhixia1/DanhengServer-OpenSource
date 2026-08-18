using EggLink.DanhengServer.GameServer.Game.Rogue;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketSyncRogueVirtualItemScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncRogueVirtualItemScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueVirtualItemScNotify(BaseRogueInstance instance) : base(
        CmdIds.SyncRogueVirtualItemInfoScNotify)
    {
        var proto = new SyncRogueVirtualItemInfoScNotify
        {
            RogueVirtualItemInfo = new RogueVirtualItemInfo
            {
                //RogueMoney = (uint)instance.CurMoney,
            }
        };

        SetData(proto);
    }
}