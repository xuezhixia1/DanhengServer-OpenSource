using EggLink.DanhengServer.GameServer.Server.Packet.Send.RechargeGift;
using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.RechargeGift;

[Opcode(CmdIds.GetRechargeGiftInfoCsReq)]
public class HandlerGetRechargeGiftInfoCsReq : Handler
{
    /// <summary>
    /// 处理 <c>GetRechargeGiftInfoCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.SendPacket(new PacketGetRechargeGiftInfoScRsp());
    }
}