namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueHandbookMiracle.json")]
public class RogueHandbookMiracleExcel : ExcelResource
{
    public int MiracleHandbookID { get; set; }
    public int MiracleReward { get; set; }

    public List<int> MiracleTypeList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MiracleHandbookID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueHandbookMiracleData.Add(GetId(), this);
    }
}