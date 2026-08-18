using EggLink.DanhengServer.Enums.GridFight;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightAugmentMonster.json")]
public class GridFightAugmentMonsterExcel : ExcelResource
{
    public uint DivisionLevel { get; set; }
    public uint EnemyDiffLvAdd { get; set; }
    [JsonConverter(typeof(StringEnumConverter))] public GridFightAugmentQualityEnum Quality { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)DivisionLevel;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightAugmentMonsterData.TryAdd(DivisionLevel, []);
        GameData.GridFightAugmentMonsterData[DivisionLevel][Quality] = this;
    }
}