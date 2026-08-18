using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightCamp.json")]
public class GridFightCampExcel : ExcelResource
{
    public uint ID { get; set; }
    public uint SeasonID { get; set; }
    public uint BossBattleArea { get; set; }
    public uint IfRandomEnabled { get; set; }
    public uint InitialRandomCode { get; set; }
    public List<uint> BattleAreaList { get; set; } = [];
    public List<uint> MonsterList { get; set; } = [];

    [JsonIgnore] public List<GridFightMonsterExcel> Monsters { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)ID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightCampData.TryAdd(ID, this);
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        foreach (var monsterId in MonsterList)
        {
            if (GameData.GridFightMonsterData.TryGetValue(monsterId, out var monster))
            {
                Monsters.Add(monster);
            }
        }
    }
}