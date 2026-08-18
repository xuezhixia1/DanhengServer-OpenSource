namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("OfferingTypeConfig.json")]
public class OfferingTypeConfigExcel : ExcelResource
{
    public int MaxLevel { get; set; }
    public int ItemID { get; set; }
    public int ActivityModuleID { get; set; }
    public int LongTailLimit { get; set; }
    public int ID { get; set; }
    public int UnlockID { get; set; }
    public bool IsAutoOffer { get; set; }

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
        GameData.OfferingTypeConfigData.TryAdd(ID, this);
    }
}