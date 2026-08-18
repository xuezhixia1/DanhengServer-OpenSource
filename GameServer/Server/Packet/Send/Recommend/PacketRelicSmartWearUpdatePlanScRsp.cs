using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Recommend;

public class PacketRelicSmartWearUpdatePlanScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RelicSmartWearUpdatePlanScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRelicSmartWearUpdatePlanScRsp(RelicSmartWearPlan relicPlan)
        : base(CmdIds.RelicSmartWearUpdatePlanScRsp)
    {
        var proto = new RelicSmartWearUpdatePlanScRsp
        {
            RelicPlan = relicPlan
        };

        SetData(proto);
    }
}