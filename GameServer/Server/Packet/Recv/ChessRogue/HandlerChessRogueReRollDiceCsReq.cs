using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.ChessRogue;

[Opcode(CmdIds.ChessRogueReRollDiceCsReq)]
public class HandlerChessRogueReRollDiceCsReq : Handler
{
    /// <summary>
    /// 处理 <c>ChessRogueReRollDiceCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        if (connection.Player!.ChessRogueManager?.RogueInstance == null) return;
        await connection.Player!.ChessRogueManager.RogueInstance.ReRollDice();
    }
}