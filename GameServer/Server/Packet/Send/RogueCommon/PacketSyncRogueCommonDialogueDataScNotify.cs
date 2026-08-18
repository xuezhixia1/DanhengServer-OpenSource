using EggLink.DanhengServer.GameServer.Game.Rogue.Event;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueCommon;

public class PacketSyncRogueCommonDialogueDataScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncRogueCommonDialogueDataScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueCommonDialogueDataScNotify(List<RogueEventInstance> rogueEvent) : base(
        CmdIds.SyncRogueCommonDialogueDataScNotify)
    {
        var proto = new SyncRogueCommonDialogueDataScNotify();

        proto.DialogueDataList.AddRange(rogueEvent.Select(x => x.ToProto()));

        SetData(proto);
    }
}