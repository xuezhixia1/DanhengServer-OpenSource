namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightDivisionStage.json")]
public class GridFightDivisionStageExcel : ExcelResource
{
    public uint DivisionID { get; set; }
    public uint EnemyDifficultyLevel { get; set; }
    public List<uint> AffixChooseNumList { get; set; } = [];
    public uint ExpModify { get; set; }
    public uint SeasonID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)DivisionID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightDivisionStageData.TryAdd(DivisionID, this);
    }
}