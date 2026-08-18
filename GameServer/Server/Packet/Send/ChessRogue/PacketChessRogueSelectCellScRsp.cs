using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueSelectCellScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueSelectCellScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChessRogueSelectCellScRsp(int cellId) : base(CmdIds.ChessRogueSelectCellScRsp)
    {
        var proto = new ChessRogueSelectCellScRsp
        {
            CellId = (uint)cellId
        };

        SetData(proto);
    }
}