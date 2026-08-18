namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ChallengeBossMazeExtra.json")]
public class ChallengeBossExtraExcel : ExcelResource
{
    public int ID { get; set; }
    public int MonsterID1 { get; set; }
    public int MonsterID2 { get; set; }


    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ID;
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        if (GameData.ChallengeConfigData.ContainsKey(ID))
        {
            var challengeExcel = GameData.ChallengeConfigData[ID];
            challengeExcel.SetBossExcel(this);
        }
    }
}