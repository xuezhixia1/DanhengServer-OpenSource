using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Activity;

public class PacketTakeTrialActivityRewardScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>TakeTrialActivityRewardScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketTakeTrialActivityRewardScRsp(uint stageId, List<ItemData> rewards) : base(
        CmdIds.TakeTrialActivityRewardScRsp)
    {
        var proto = new TakeTrialActivityRewardScRsp
        {
            StageId = stageId,
            Reward = new ItemList()
        };
        proto.Reward.ItemList_.Add(rewards.Select(x => x.ToProto()).ToArray());

        SetData(proto);
    }
}