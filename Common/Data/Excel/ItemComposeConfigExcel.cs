namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ItemComposeConfig.json")]
public class ItemComposeConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public int ItemID { get; set; }
    public int CoinCost { get; set; }
    public List<MaterialItem> MaterialCost { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.ItemComposeConfigData[ID] = this;
    }
}

public class MaterialItem
{
    public int ItemID { get; set; }
    public int ItemNum { get; set; }
}