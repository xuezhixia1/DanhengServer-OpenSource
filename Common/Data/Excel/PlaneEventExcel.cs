namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("PlaneEvent.json")]
public class PlaneEventExcel : ExcelResource
{
    public int EventID { get; set; }
    public int WorldLevel { get; set; }
    public int Reward { get; set; }
    public List<int> DropList { get; set; } = [];
    public int StageID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return EventID * 10 + WorldLevel;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.PlaneEventData.Add(GetId(), this);
    }
}