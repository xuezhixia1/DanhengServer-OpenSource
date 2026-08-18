using EggLink.DanhengServer.GameServer.Server.Packet.Send.StoryLine;
using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.StoryLine;

[Opcode(CmdIds.GetStoryLineInfoCsReq)]
public class HandlerGetStoryLineInfoCsReq : Handler
{
    /// <summary>
    /// 处理 <c>GetStoryLineInfoCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        await connection.SendPacket(new PacketGetStoryLineInfoScRsp(connection.Player!));
    }
}