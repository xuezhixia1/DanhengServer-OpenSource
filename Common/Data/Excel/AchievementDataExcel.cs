namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("AchievementData.json")]
public class AchievementDataExcel : ExcelResource
{
    public int QuestID { get; set; }
    public int AchievementID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return AchievementID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.AchievementDataData.TryAdd(AchievementID, this);
    }
}