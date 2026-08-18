using EggLink.DanhengServer.GameServer.Server.Packet.Send.Mission;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.Mission;

[Opcode(CmdIds.GetMissionStatusCsReq)]
public class HandlerGetMissionStatusCsReq : Handler
{
    /// <summary>
    /// 处理 <c>GetMissionStatusCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        var req = GetMissionStatusCsReq.Parser.ParseFrom(data);
        if (req != null) await connection.SendPacket(new PacketGetMissionStatusScRsp(req, connection.Player!));
    }
}