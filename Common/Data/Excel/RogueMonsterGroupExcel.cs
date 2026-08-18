namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMonsterGroup.json")]
public class RogueMonsterGroupExcel : ExcelResource
{
    public Dictionary<string, double> RogueMonsterListAndWeight { get; set; } = [];
    public int RogueMonsterGroupID { get; set; }
    public int EliteGroup { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return RogueMonsterGroupID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueMonsterGroupData.Add(GetId(), this);
    }
}