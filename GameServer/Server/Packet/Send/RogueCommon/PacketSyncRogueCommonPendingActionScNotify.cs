using EggLink.DanhengServer.Enums.Rogue;
using EggLink.DanhengServer.GameServer.Game.Rogue;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueCommon;

public class PacketSyncRogueCommonPendingActionScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncRogueCommonPendingActionScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueCommonPendingActionScNotify(RogueActionInstance actionInstance, RogueSubModeEnum rogueSubmode)
        : base(
            CmdIds.SyncRogueCommonPendingActionScNotify)
    {
        var proto = new SyncRogueCommonPendingActionScNotify
        {
            Action = actionInstance.ToProto(),
            RogueSubMode = (uint)rogueSubmode
        };

        SetData(proto);
    }
}