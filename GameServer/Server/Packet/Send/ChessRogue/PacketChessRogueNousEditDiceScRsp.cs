using EggLink.DanhengServer.Database.ChessRogue;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueNousEditDiceScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueNousEditDiceScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChessRogueNousEditDiceScRsp(ChessRogueNousDiceData diceData) : base(CmdIds.ChessRogueNousEditDiceScRsp)
    {
        var proto = new ChessRogueNousEditDiceScRsp
        {
            QueryDiceInfo = diceData.ToProto()
        };

        SetData(proto);
    }
}