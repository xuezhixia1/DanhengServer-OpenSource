namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMagicDifficultyComp.json")]
public class RogueMagicDifficultyCompExcel : ExcelResource
{
    public int DifficultyCompID { get; set; }
    public int Level { get; set; }
    public int UnlockID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return DifficultyCompID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueMagicDifficultyCompData.Add(DifficultyCompID, this);
    }
}