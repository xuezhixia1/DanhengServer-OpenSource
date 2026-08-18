using EggLink.DanhengServer.Enums.GridFight;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightTraitBonus.json")]
public class GridFightTraitBonusExcel : ExcelResource
{
    public uint ID { get; set; }
    public uint BonusThreshold { get; set; }
    public List<uint> BonusParamList { get; set; } = [];

    [JsonConverter(typeof(StringEnumConverter))]
    public GridFightTraitBonusTypeEnum BonusType { get; set; }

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
        GameData.GridFightTraitBonusData.TryAdd(ID, []);
        GameData.GridFightTraitBonusData[ID].TryAdd(BonusThreshold, this);
    }
}