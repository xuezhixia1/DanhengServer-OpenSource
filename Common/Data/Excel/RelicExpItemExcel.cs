namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RelicExpItem.json")]
public class RelicExpItemExcel : ExcelResource
{
    public int ItemID { get; set; }
    public int ExpProvide { get; set; }
    public int CoinCost { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ItemID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RelicExpItemData[ItemID] = this;
    }
}