using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.GridFight;

public class PacketGridFightHandlePendingActionScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GridFightHandlePendingActionScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGridFightHandlePendingActionScRsp(uint pos) : base(CmdIds.GridFightHandlePendingActionScRsp)
    {
        var proto = new GridFightHandlePendingActionScRsp
        {
            QueuePosition = pos
        };

        SetData(proto);
    }
}