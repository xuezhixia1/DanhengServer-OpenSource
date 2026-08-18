using EggLink.DanhengServer.Enums.GridFight;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightBasicBonusPoolV2.json")]
public class GridFightBasicBonusPoolV2Excel : ExcelResource
{
    public uint BonusID { get; set; }
    public uint Value { get; set; }
    public uint BonusTypeParam { get; set; }
    public List<uint> BonusTypeParamList { get; set; } = [];

    [JsonConverter(typeof(StringEnumConverter))]
    public GridFightBonusTypeEnum BonusType { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)BonusID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightBasicBonusPoolV2Data.TryAdd(BonusID, this);
    }
}