using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.GridFight;

public class PacketGridFightGetDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GridFightGetDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGridFightGetDataScRsp(PlayerInstance player) : base(CmdIds.GridFightGetDataScRsp)
    {
        var proto = new GridFightGetDataScRsp
        {
            RogueGetInfo = player.GridFightManager!.ToProto()
        };

        if (player.GridFightManager!.GridFightInstance != null)
            proto.FightCurrentInfo = player.GridFightManager!.GridFightInstance.ToProto();

        SetData(proto);
    }
}