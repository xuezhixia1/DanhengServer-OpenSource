namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MonsterConfig.json")]
public class MonsterConfigExcel : ExcelResource
{
    public int MonsterID { get; set; }
    public int MonsterTemplateID { get; set; }
    public int HardLevelGroup { get; set; }
    public List<int> SummonIDList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MonsterID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MonsterConfigData.Add(MonsterID, this);
    }
}