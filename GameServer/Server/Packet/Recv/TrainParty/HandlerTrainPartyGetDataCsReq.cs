using EggLink.DanhengServer.GameServer.Server.Packet.Send.TrainParty;
using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.TrainParty;

[Opcode(CmdIds.TrainPartyGetDataCsReq)]
public class HandlerTrainPartyGetDataCsReq : Handler
{
    /// <summary>
    /// 处理 <c>TrainPartyGetDataCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.SendPacket(new PacketTrainPartyGetDataScRsp(connection.Player!));
    }
}