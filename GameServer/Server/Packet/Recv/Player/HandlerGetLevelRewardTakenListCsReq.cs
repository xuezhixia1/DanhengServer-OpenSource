using EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;
using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.Player;

[Opcode(CmdIds.GetLevelRewardTakenListCsReq)]
public class HandlerGetLevelRewardTakenListCsReq : Handler
{
    /// <summary>
    /// 处理 <c>GetLevelRewardTakenListCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.SendPacket(new PacketGetLevelRewardTakenListScRsp(connection.Player!));
    }
}