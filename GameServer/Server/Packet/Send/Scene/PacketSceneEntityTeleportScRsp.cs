using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketSceneEntityTeleportScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SceneEntityTeleportScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSceneEntityTeleportScRsp(EntityMotion motion) : base(CmdIds.SceneEntityTeleportScRsp)
    {
        var proto = new SceneEntityTeleportScRsp
        {
            EntityMotion = motion
        };

        SetData(proto);
    }
}