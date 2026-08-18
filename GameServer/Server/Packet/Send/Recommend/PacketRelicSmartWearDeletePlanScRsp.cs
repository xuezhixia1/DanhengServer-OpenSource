using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Recommend;

public class PacketRelicSmartWearDeletePlanScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RelicSmartWearDeletePlanScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRelicSmartWearDeletePlanScRsp(uint uniqueId)
        : base(CmdIds.RelicSmartWearDeletePlanScRsp)
    {
        var proto = new RelicSmartWearDeletePlanScRsp
        {
            UniqueId = uniqueId
        };

        SetData(proto);
    }
}