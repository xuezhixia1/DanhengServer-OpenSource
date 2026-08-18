using EggLink.DanhengServer.GameServer.Game.RogueMagic;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueMagic;

public class PacketRogueMagicEnterRoomScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueMagicEnterRoomScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueMagicEnterRoomScRsp(Retcode ret, RogueMagicInstance? instance) : base(
        CmdIds.RogueMagicEnterRoomScRsp)
    {
        var proto = new RogueMagicEnterRoomScRsp
        {
            Retcode = (uint)ret
        };

        if (instance != null)
            proto.RogueTournCurSceneInfo = instance.ToCurSceneInfo();

        SetData(proto);
    }
}