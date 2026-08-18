using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueTourn;

public class PacketRogueTournQueryScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueTournQueryScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueTournQueryScRsp(PlayerInstance player) : base(CmdIds.RogueTournQueryScRsp)
    {
        var proto = new RogueTournQueryScRsp
        {
            RogueGetInfo = player.RogueTournManager!.ToProto()
        };

        SetData(proto);
    }
}