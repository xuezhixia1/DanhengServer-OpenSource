using EggLink.DanhengServer.GameServer.Game.RogueTourn;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueTourn;

public class PacketRogueTournEnterLayerScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueTournEnterLayerScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueTournEnterLayerScRsp(Retcode ret, RogueTournInstance? instance) : base(
        CmdIds.RogueTournEnterLayerScRsp)
    {
        var proto = new RogueTournEnterLayerScRsp
        {
            Retcode = (uint)ret
        };

        if (instance != null)
            proto.RogueTournCurSceneInfo = instance.ToCurSceneInfo();

        SetData(proto);
    }
}