namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ChallengePeakBossConfig.json")]
public class ChallengePeakBossConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public int HardTarget { get; set; }
    public int ColorMedalTarget { get; set; }
    public List<int> HardEventIDList { get; set; } = [];
    public List<int> HardTagList { get; set; } = [];
    public List<int> BuffList { get; set; } = [];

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
        GameData.ChallengePeakBossConfigData.TryAdd(ID, this);
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        GameData.ChallengePeakConfigData[ID].BossExcel = this;
    }
}