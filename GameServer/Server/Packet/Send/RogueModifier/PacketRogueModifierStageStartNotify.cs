using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueModifier;

public class PacketRogueModifierStageStartNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueModifierStageStartNotify</c> 协议包并写入数据。
    /// </summary>
    public PacketRogueModifierStageStartNotify(RogueModifierSourceType source) : base(
        CmdIds.RogueModifierStageStartNotify)
    {
        var proto = new RogueModifierStageStartNotify
        {
            ModifierSourceType = source
        };

        SetData(proto);
    }
}