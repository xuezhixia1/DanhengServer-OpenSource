namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ChallengeStoryMazeExtra.json")]
public class ChallengeStoryExtraExcel : ExcelResource
{
    public int ID { get; set; }
    public uint TurnLimit { get; set; }
    public int ClearScore { get; set; }
    public List<int>? BattleTargetID { get; set; }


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
            challengeExcel.SetStoryExcel(this);
        }
    }
}