using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueModifier;

public class PacketRogueModifierSelectCellScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueModifierSelectCellScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueModifierSelectCellScRsp(uint cellId) : base(CmdIds.RogueModifierSelectCellScRsp)
    {
        var proto = new RogueModifierSelectCellScRsp
        {
            CellId = cellId
        };

        SetData(proto);
    }
}