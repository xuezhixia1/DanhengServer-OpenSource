namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightMonster.json")]
public class GridFightMonsterExcel : ExcelResource
{
    public uint MonsterID { get; set; }
    public uint Star3EliteGroup3 { get; set; }
    public uint MonsterTier { get; set; }
    public uint Star1EliteGroup3 { get; set; }
    public uint Star4EliteGroup3 { get; set; }
    public uint Star2EliteGroup3 { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)MonsterID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightMonsterData.TryAdd(MonsterID, this);
    }
}