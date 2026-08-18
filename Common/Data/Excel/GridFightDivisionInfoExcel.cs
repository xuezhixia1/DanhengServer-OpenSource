namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightDivisionInfo.json")]
public class GridFightDivisionInfoExcel : ExcelResource
{
    public uint ID { get; set; }
    public uint SeasonID { get; set; }
    public uint Progress { get; set; }
    public uint DivisionLevel { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)ID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightDivisionInfoData.TryAdd(ID, this);
    }
}