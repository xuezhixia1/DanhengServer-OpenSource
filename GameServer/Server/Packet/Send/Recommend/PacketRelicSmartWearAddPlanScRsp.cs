using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Recommend;

public class PacketRelicSmartWearAddPlanScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RelicSmartWearAddPlanScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRelicSmartWearAddPlanScRsp(RelicSmartWearPlan addPlan) : base(CmdIds.RelicSmartWearAddPlanScRsp)
    {
        var proto = new RelicSmartWearAddPlanScRsp
        {
            RelicPlan = addPlan
        };

        SetData(proto);
    }
}