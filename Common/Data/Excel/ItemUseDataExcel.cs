namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ItemUseData.json")]
public class ItemUseDataExcel : ExcelResource
{
    public int UseDataID { get; set; }
    public int UseMultipleMax { get; set; }
    public List<int> UseParam { get; set; } = [];
    public bool IsAutoUse { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return UseDataID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.ItemUseDataData.TryAdd(UseDataID, this);
    }
}