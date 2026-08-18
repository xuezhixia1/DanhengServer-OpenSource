using EggLink.DanhengServer.GameServer.Server.Packet.Send.BattleCollege;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.BattleCollege;

[Opcode(CmdIds.StartBattleCollegeCsReq)]
public class HandlerStartBattleCollegeCsReq : Handler
{
    /// <summary>
    /// 处理 <c>StartBattleCollegeCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        var req = StartBattleCollegeCsReq.Parser.ParseFrom(data);
        var player = connection.Player!;
        var resp = player.BattleManager?.StartBattleCollege((int)req.Id);
        if (resp != null)
            await connection.SendPacket(new PacketStartBattleCollegeScRsp(req.Id, resp.Value.Item1, resp.Value.Item2));
        else
            await connection.SendPacket(new PacketStartBattleCollegeScRsp(req.Id, Retcode.RetWaitLogin, null));
    }
}