using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.ChessRogue;

[Opcode(CmdIds.ChessRogueEnterNextLayerCsReq)]
public class HandlerChessRogueEnterNextLayerCsReq : Handler
{
    /// <summary>
    /// 处理 <c>ChessRogueEnterNextLayerCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.Player!.ChessRogueManager!.RogueInstance!.EnterNextLayer();
    }
}