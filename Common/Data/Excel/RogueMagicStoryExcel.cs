namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMagicStory.json")]
public class RogueMagicStoryExcel : ExcelResource
{
    public int StoryID { get; set; }
    public bool IsHide { get; set; }
    public int UnLockDisplay { get; set; }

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
        GameData.RogueMagicStoryData.Add(StoryID, this);
    }
}