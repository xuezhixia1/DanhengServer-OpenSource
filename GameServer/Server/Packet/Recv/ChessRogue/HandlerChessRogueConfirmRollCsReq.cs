using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.ChessRogue;

[Opcode(CmdIds.ChessRogueConfirmRollCsReq)]
public class HandlerChessRogueConfirmRollCsReq : Handler
{
    /// <summary>
    /// 处理 <c>ChessRogueConfirmRollCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.Player!.ChessRogueManager!.RogueInstance!.ConfirmRoll();
    }
}