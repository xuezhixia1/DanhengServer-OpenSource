using EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueTourn;
using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.RogueTourn;

[Opcode(CmdIds.RogueTournQueryCsReq)]
public class HandlerRogueTournQueryCsReq : Handler
{
    /// <summary>
    /// 处理 <c>RogueTournQueryCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.SendPacket(new PacketRogueTournQueryScRsp(connection.Player!));
    }
}