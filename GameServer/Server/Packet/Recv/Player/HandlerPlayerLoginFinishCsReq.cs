using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.Player;

[Opcode(CmdIds.PlayerLoginFinishCsReq)]
public class HandlerPlayerLoginFinishCsReq : Handler
{
    /// <summary>
    /// 处理 <c>PlayerLoginFinishCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.SendPacket(CmdIds.PlayerLoginFinishScRsp);
        //var list = connection.Player!.MissionManager!.GetRunningSubMissionIdList();
        //await connection.SendPacket(new PacketMonthCardRewardNotify([new ItemData
        //{
        //    ItemId = 1,
        //    Count = 90
        //}]));
    }
}