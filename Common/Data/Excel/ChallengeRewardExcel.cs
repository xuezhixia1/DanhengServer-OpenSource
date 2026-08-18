namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ChallengeMazeRewardLine.json,ChallengeStoryRewardLine.json", true)]
public class ChallengeRewardExcel : ExcelResource
{
    public int GroupID { get; set; }
    public int StarCount { get; set; }
    public int RewardID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (GroupID << 16) + StarCount;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        if (!GameData.ChallengeRewardData.ContainsKey(GroupID))
            GameData.ChallengeRewardData[GroupID] = new List<ChallengeRewardExcel>();
        GameData.ChallengeRewardData[GroupID].Add(this);
    }
}