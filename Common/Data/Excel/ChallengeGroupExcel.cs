namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ChallengeGroupConfig.json,ChallengeStoryGroupConfig.json,ChallengeBossGroupConfig.json",
    true)]
public class ChallengeGroupExcel : ExcelResource
{
    public int GroupID { get; set; }
    public int RewardLineGroupID { get; set; }
    public int SchduleID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return GroupID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.ChallengeGroupData[GroupID] = this;
    }
}