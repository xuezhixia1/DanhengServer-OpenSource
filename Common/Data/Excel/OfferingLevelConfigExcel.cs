namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("OfferingLevelConfig.json")]
public class OfferingLevelConfigExcel : ExcelResource
{
    public int ItemCost { get; set; }
    public int Level { get; set; }
    public int RewardID { get; set; }
    public int TypeID { get; set; }
    public int UnlockID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return TypeID * 1000 + Level;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.OfferingLevelConfigData.TryAdd(TypeID, []);
        GameData.OfferingLevelConfigData[TypeID].Add(Level, this);
    }
}