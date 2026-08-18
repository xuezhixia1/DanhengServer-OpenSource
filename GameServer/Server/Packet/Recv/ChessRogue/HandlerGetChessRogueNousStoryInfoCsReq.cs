using EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;
using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.ChessRogue;

[Opcode(CmdIds.GetChessRogueNousStoryInfoCsReq)]
public class HandlerGetChessRogueNousStoryInfoCsReq : Handler
{
    /// <summary>
    /// 处理 <c>GetChessRogueNousStoryInfoCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.SendPacket(new PacketGetChessRogueNousStoryInfoScRsp());
    }
}