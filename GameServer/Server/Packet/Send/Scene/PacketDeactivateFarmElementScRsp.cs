using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketDeactivateFarmElementScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>DeactivateFarmElementScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDeactivateFarmElementScRsp(uint id) : base(CmdIds.DeactivateFarmElementScRsp)
    {
        var proto = new DeactivateFarmElementScRsp
        {
            EntityId = id
        };

        SetData(proto);
    }
}