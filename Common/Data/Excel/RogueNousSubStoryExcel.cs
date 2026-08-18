namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueNousSubStory.json")]
public class RogueNousSubStoryExcel : ExcelResource
{
    public int StoryID { get; set; }
    public int Layer { get; set; }
    public int MaxNousValue { get; set; }
    public List<int> NextIDList { get; set; } = [];
    public int RequireArea { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return StoryID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueNousSubStoryData.Add(GetId(), this);
    }
}