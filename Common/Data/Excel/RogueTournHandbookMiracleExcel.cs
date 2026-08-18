namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournHandbookMiracle.json")]
public class RogueTournHandbookMiracleExcel : ExcelResource
{
    public int HandbookMiracleID { get; set; }
    public int MiracleDisplayID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return HandbookMiracleID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournHandbookMiracleData.TryAdd(GetId(), this);
    }
}