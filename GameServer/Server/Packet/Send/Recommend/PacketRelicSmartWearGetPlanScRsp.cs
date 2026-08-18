using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Recommend;

public class PacketRelicSmartWearGetPlanScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RelicSmartWearGetPlanScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRelicSmartWearGetPlanScRsp(uint avatarId, List<RelicSmartWearPlan> relicPlan)
        : base(CmdIds.RelicSmartWearGetPlanScRsp)
    {
        var proto = new RelicSmartWearGetPlanScRsp
        {
            AvatarId = avatarId,
            RelicPlanList = { relicPlan }
        };

        SetData(proto);
    }
}