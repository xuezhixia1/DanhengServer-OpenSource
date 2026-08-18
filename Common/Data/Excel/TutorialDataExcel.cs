namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("TutorialData.json")]
public class TutorialDataExcel : ExcelResource
{
    public int TutorialID { get; set; }
    public int Priority { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return TutorialID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.TutorialDataData.TryAdd(TutorialID, this);
    }
}