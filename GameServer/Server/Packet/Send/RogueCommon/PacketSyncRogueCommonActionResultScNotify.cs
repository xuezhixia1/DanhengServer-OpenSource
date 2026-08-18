using EggLink.DanhengServer.Enums.Rogue;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueCommon;

public class PacketSyncRogueCommonActionResultScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncRogueCommonActionResultScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueCommonActionResultScNotify(RogueSubModeEnum rogueSubmode, RogueCommonActionResult result,
        RogueCommonActionResultDisplayType displayType = RogueCommonActionResultDisplayType.None) : base(
        CmdIds.SyncRogueCommonActionResultScNotify)
    {
        var proto = new SyncRogueCommonActionResultScNotify
        {
            RogueSubMode = (uint)rogueSubmode,
            DisplayType = displayType
        };

        proto.ActionResultList.Add(result);

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>SyncRogueCommonActionResultScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueCommonActionResultScNotify(RogueSubModeEnum rogueSubmode,
        List<RogueCommonActionResult> results,
        RogueCommonActionResultDisplayType displayType = RogueCommonActionResultDisplayType.None) : base(
        CmdIds.SyncRogueCommonActionResultScNotify)
    {
        var proto = new SyncRogueCommonActionResultScNotify
        {
            RogueSubMode = (uint)rogueSubmode,
            DisplayType = displayType
        };

        proto.ActionResultList.AddRange(results);

        SetData(proto);
    }
}