namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MonsterTemplateConfig.json")]
public class MonsterTemplateConfigExcel : ExcelResource
{
    public int MonsterTemplateID { get; set; }
    public List<int> NPCMonsterList { get; set; } = [];
    public int MonsterCampID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MonsterTemplateID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MonsterTemplateConfigData.Add(MonsterTemplateID, this);
    }
}