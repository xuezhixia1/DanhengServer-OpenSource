namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ChallengePeakGroupConfig.json")]
public class ChallengePeakGroupConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public int RewardGroupID { get; set; }
    public int MapEntranceID { get; set; }
    public int MapEntranceBoss { get; set; }
    public int BossLevelID { get; set; }
    public List<int> PreLevelIDList { get; set; } = [];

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
        GameData.ChallengePeakGroupConfigData.TryAdd(ID, this);
    }
}