using EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;
using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.Rogue;

[Opcode(CmdIds.GetRogueInitialScoreCsReq)]
public class HandlerGetRogueInitialScoreCsReq : Handler
{
    /// <summary>
    /// 处理 <c>GetRogueInitialScoreCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.SendPacket(new PacketGetRogueInitialScoreScRsp(connection.Player!));
    }
}