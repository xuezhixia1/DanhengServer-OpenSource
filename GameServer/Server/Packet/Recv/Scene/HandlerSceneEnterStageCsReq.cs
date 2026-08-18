using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.Scene;

[Opcode(CmdIds.SceneEnterStageCsReq)]
public class HandlerSceneEnterStageCsReq : Handler
{
    /// <summary>
    /// 处理 <c>SceneEnterStageCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        var req = SceneEnterStageCsReq.Parser.ParseFrom(data);
        var player = connection.Player!;
        await player.BattleManager!.StartStage((int)req.EventId);
    }
}