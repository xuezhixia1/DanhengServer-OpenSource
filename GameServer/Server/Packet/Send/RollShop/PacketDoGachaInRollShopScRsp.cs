using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RollShop;

public class PacketDoGachaInRollShopScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>DoGachaInRollShopScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDoGachaInRollShopScRsp(uint RollShopId, ItemList reward, uint type) : base(
        CmdIds.DoGachaInRollShopScRsp)
    {
        var proto = new DoGachaInRollShopScRsp();

        proto.RollShopId = RollShopId;
        proto.RewardDisplayType = type; //Reward type display
        proto.Reward = reward;

        SetData(proto);
    }
}