namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ShopConfig.json")]
public class ShopConfigExcel : ExcelResource
{
    public int ShopID { get; set; }
    public int ShopType { get; set; }

    public List<ShopGoodsConfigExcel> Goods { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ShopID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.ShopConfigData.Add(GetId(), this);
    }
}