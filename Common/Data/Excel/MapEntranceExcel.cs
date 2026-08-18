namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MapEntrance.json", true)]
public class MapEntranceExcel : ExcelResource
{
    public int ID { get; set; }
    public int PlaneID { get; set; }
    public int FloorID { get; set; }
    public int StartGroupID { get; set; }
    public int StartAnchorID { get; set; }

    public List<int> FinishMainMissionList { get; set; } = [];
    public List<int> FinishSubMissionList { get; set; } = [];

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
        GameData.MapEntranceData.Add(ID, this);
    }
}