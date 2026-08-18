using EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.Friend;

[Opcode(CmdIds.AddBlacklistCsReq)]
public class HandlerAddBlacklistCsReq : Handler
{
    /// <summary>
    /// 处理 <c>AddBlacklistCsReq</c> 请求。
    /// </summary>
    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        var req = AddBlacklistCsReq.Parser.ParseFrom(data);

        var player = await connection.Player!.FriendManager!.AddBlackList((int)req.Uid);

        if (player != null)
            await connection.SendPacket(new PacketAddBlacklistScRsp(player));
        else
            await connection.SendPacket(new PacketAddBlacklistScRsp());
    }
}