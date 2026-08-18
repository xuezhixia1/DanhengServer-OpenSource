namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueNousMainStory.json")]
public class RogueNousMainStoryExcel : ExcelResource
{
    public int StoryID { get; set; }
    public int Layer { get; set; }
    public int RogueNPCID { get; set; }
    public int QuestID { get; set; }
    public int StoryGroup { get; set; }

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
        GameData.RogueNousMainStoryData.Add(GetId(), this);
    }
}