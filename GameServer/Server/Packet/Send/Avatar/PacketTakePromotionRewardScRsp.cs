using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Avatar;

public class PacketTakePromotionRewardScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>TakePromotionRewardScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketTakePromotionRewardScRsp() : base(CmdIds.TakePromotionRewardScRsp)
    {
        var itemList = new Proto.Item
        {
            ItemId = 101,
            Num = 1
        };

        var rsp = new TakePromotionRewardScRsp
        {
            RewardList = new ItemList
            {
                ItemList_ = { itemList }
            }
        };

        SetData(rsp);
    }
}