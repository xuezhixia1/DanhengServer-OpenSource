namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightSeasonTalent.json")]
public class GridFightSeasonTalentExcel : ExcelResource
{
    public uint ID { get; set; }
    public uint Cost { get; set; }
    public uint SeasonID { get; set; }
    public List<uint> PreTalentIDList { get; set; } = [];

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
        GameData.GridFightSeasonTalentData.TryAdd(ID, this);
    }
}