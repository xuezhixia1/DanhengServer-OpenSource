using EggLink.DanhengServer.GameServer.Game.ChessRogue.Modifier;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueModifier;

public class PacketRogueModifierDelNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueModifierDelNotify</c> 协议包并写入数据。
    /// </summary>
    public PacketRogueModifierDelNotify(ChessRogueDiceModifierInstance modifier) : base(CmdIds.RogueModifierDelNotify)
    {
        var proto = new RogueModifierDelNotify
        {
            ModifierId = (ulong)modifier.ModifierId
        };

        SetData(proto);
    }
}