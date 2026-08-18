using EggLink.DanhengServer.GameServer.Game.ChessRogue;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueEnterCellScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueEnterCellScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChessRogueEnterCellScRsp(uint cellId, ChessRogueInstance rogue) : base(CmdIds.ChessRogueEnterCellScRsp)
    {
        var proto = new ChessRogueEnterCellScRsp
        {
            CellId = cellId,
            StageInfo = rogue.ToStageProto(),
            Info = rogue.ToRogueGameInfo()
        };

        SetData(proto);
    }
}