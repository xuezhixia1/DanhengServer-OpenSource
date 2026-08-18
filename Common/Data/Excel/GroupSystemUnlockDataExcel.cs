namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GroupSystemUnlockData.json")]
public class GroupSystemUnlockDataExcel : ExcelResource
{
    public int GroupSystemUnlockID { get; set; }
    public int UnlockID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return GroupSystemUnlockID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GroupSystemUnlockDataData[GroupSystemUnlockID] = this;
    }
}