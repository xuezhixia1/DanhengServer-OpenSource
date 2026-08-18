namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ChallengeTargetConfig.json,ChallengeStoryTargetConfig.json", true)]
public class ChallengeTargetExcel : ExcelResource
{
    public enum ChallengeType
    {
        None,
        ROUNDS,
        DEAD_AVATAR,
        KILL_MONSTER,
        AVATAR_BASE_TYPE_MORE,
        AVATAR_BASE_TYPE_LESS,
        ROUNDS_LEFT,
        TOTAL_SCORE
    }

    public int ID { get; set; }
    public ChallengeType ChallengeTargetType { get; set; }
    public int ChallengeTargetParam1 { get; set; }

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
        GameData.ChallengeTargetData[ID] = this;
    }
}