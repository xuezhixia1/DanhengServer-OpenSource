namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMonster.json")]
public class RogueMonsterExcel : ExcelResource
{
    public int RogueMonsterID { get; set; }
    public int NpcMonsterID { get; set; }
    public int EventID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return RogueMonsterID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueMonsterData.Add(RogueMonsterID, this);
    }
}