using EggLink.DanhengServer.Data;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Shop;

public class PacketGetShopListScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetShopListScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetShopListScRsp(uint shopType) : base(CmdIds.GetShopListScRsp)
    {
        var proto = new GetShopListScRsp
        {
            ShopType = shopType
        };

        foreach (var item in GameData.ShopConfigData.Values)
            if (item.ShopType == shopType && item.Goods.Count > 0)
                proto.ShopList.Add(new Proto.Shop
                {
                    ShopId = (uint)item.ShopID,
                    CityLevel = 1,
                    EndTime = uint.MaxValue,
                    GoodsList = { item.Goods.Where(x => x.ItemID != 0).Select(g => g.ToProto()) }
                });

        SetData(proto);
    }
}