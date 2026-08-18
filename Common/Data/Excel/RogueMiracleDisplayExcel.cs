namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMiracleDisplay.json")]
public class RogueMiracleDisplayExcel : ExcelResource
{
    public int MiracleDisplayID { get; set; }
    public HashName MiracleName { get; set; } = new();

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MiracleDisplayID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueMiracleDisplayData.Add(GetId(), this);
    }
}