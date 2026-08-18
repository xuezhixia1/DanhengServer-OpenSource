using EggLink.DanhengServer.GameServer.Game.Rogue.Event;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueCommon;

public class PacketSyncRogueCommonDialogueOptionFinishScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncRogueCommonDialogueOptionFinishScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueCommonDialogueOptionFinishScNotify(RogueEventInstance instance) : base(
        CmdIds.SyncRogueCommonDialogueOptionFinishScNotify)
    {
        var proto = new SyncRogueCommonDialogueOptionFinishScNotify
        {
            EventUniqueId = (uint)instance.EventUniqueId,
            OptionId = (uint)instance.SelectedOptionId,
            ResultOptionInfo = instance.Options.Find(o => o.OptionId == instance.SelectedOptionId)!.ToProto()
        };

        SetData(proto);
    }
}