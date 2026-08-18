namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournDifficulty.json")]
public class RogueTournDifficultyExcel : ExcelResource
{
    public int DifficultyID { get; set; }
    public List<int> DifficultyCutList { get; set; } = [];
    public List<int> DifficultyLevelGroup { get; set; } = [];
    public List<int> LevelList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return DifficultyID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournDifficultyData.Add(GetId(), this);
    }
}