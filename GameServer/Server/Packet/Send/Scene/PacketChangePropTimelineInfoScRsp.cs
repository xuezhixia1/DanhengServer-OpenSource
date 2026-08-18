using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketChangePropTimelineInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChangePropTimelineInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChangePropTimelineInfoScRsp(uint entityId) : base(CmdIds.ChangePropTimelineInfoScRsp)
    {
        var proto = new ChangePropTimelineInfoScRsp
        {
            PropEntityId = entityId
        };

        SetData(proto);
    }
}