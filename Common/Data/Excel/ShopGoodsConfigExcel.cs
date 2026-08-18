using EggLink.DanhengServer.Proto;
using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ShopGoodsConfig.json")]
public class ShopGoodsConfigExcel : ExcelResource
{
    public int GoodsID { get; set; }
    public int ShopID { get; set; }
    public int ItemID { get; set; }
    public int ItemCount { get; set; }
    public List<int> CurrencyList { get; set; } = [];
    public List<int> CurrencyCostList { get; set; } = [];

    [JsonIgnore] public Dictionary<int, int> CostList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return GoodsID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        for (var i = 0; i < CurrencyList.Count; i++) CostList.Add(CurrencyList[i], CurrencyCostList[i]);
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        var shopConfig = GameData.ShopConfigData[ShopID];
        shopConfig.Goods.Add(this);
    }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public Goods ToProto()
    {
        return new Goods
        {
            EndTime = uint.MaxValue,
            GoodsId = (uint)GoodsID,
            ItemId = (uint)ItemID
        };
    }
}