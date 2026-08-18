namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournDivision.json")]
public class RogueTournDivisionExcel : ExcelResource
{
    public int DivisionLevel { get; set; }
    public int DivisionProgress { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return DivisionLevel;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournDivisionData.Add(DivisionLevel, this);
    }
}