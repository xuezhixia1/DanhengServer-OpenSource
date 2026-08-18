namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueHandBookEvent.json")]
public class RogueHandBookEventExcel : ExcelResource
{
    public int EventHandbookID { get; set; }
    public HashName EventTitle { get; set; } = new();

    public int EventReward { get; set; }
    public List<int> EventTypeList { get; set; } = [];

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
        GameData.RogueHandBookEventData.Add(GetId(), this);
    }
}