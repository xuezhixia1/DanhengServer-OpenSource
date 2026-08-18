namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MatchThreeBird.json")]
public class MatchThreeBirdExcel : ExcelResource
{
    public int UnlockLevel { get; set; }
    public int BirdID { get; set; }
    public int GuideID { get; set; }
    public int SkillID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return BirdID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MatchThreeBirdData.TryAdd(BirdID, this);
    }
}