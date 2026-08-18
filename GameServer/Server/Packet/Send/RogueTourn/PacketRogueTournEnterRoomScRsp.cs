using EggLink.DanhengServer.GameServer.Game.RogueTourn;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueTourn;

public class PacketRogueTournEnterRoomScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueTournEnterRoomScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueTournEnterRoomScRsp(Retcode ret, RogueTournInstance? instance) : base(
        CmdIds.RogueTournEnterRoomScRsp)
    {
        var proto = new RogueTournEnterRoomScRsp
        {
            Retcode = (uint)ret
        };

        if (instance != null)
            proto.RogueTournCurSceneInfo = instance.ToCurSceneInfo();

        SetData(proto);
    }
}