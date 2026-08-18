using EggLink.DanhengServer.GameServer.Game.RogueMagic;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueMagic;

public class PacketRogueMagicEnterLayerScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueMagicEnterLayerScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueMagicEnterLayerScRsp(Retcode ret, RogueMagicInstance? instance) : base(
        CmdIds.RogueMagicEnterLayerScRsp)
    {
        var proto = new RogueMagicEnterLayerScRsp
        {
            Retcode = (uint)ret
        };

        if (instance != null)
            proto.RogueTournCurSceneInfo = instance.ToCurSceneInfo();

        SetData(proto);
    }
}