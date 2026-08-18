namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournHandBookEvent.json")]
public class RogueTournHandBookEventExcel : ExcelResource
{
    public int EventHandbookID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return EventHandbookID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournHandBookEventData.TryAdd(GetId(), this);
    }
}