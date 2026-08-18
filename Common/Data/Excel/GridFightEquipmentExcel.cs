using EggLink.DanhengServer.Enums.GridFight;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightEquipment.json")]
public class GridFightEquipmentExcel : ExcelResource
{
    public uint ID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public GridFightEquipCategoryEnum EquipCategory { get; set; }


    [JsonConverter(typeof(StringEnumConverter))]
    public GridFightEquipDressTypeEnum DressRule { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public GridFightEquipFuncTypeEnum EquipFunc { get; set; }

    public List<uint> EquipFuncParamList { get; set; } = [];
    public List<uint> DressRuleParamList { get; set; } = [];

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
        GameData.GridFightEquipmentData.TryAdd(ID, this);
    }
}