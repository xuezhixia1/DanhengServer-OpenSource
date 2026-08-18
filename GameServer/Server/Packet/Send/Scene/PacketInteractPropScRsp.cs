using EggLink.DanhengServer.GameServer.Game.Scene.Entity;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketInteractPropScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>InteractPropScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketInteractPropScRsp(EntityProp? prop) : base(CmdIds.InteractPropScRsp)
    {
        var proto = new InteractPropScRsp();

        if (prop != null)
        {
            proto.PropState = (uint)prop.State;
            proto.PropEntityId = (uint)prop.EntityId;
        }

        SetData(proto);
    }
}