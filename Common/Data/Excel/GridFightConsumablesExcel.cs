using EggLink.DanhengServer.Enums.GridFight;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightConsumables.json")]
public class GridFightConsumablesExcel : ExcelResource
{
    public uint ID { get; set; }
    public bool IfStack { get; set; }
    public bool IfConsume { get; set; }
    public List<uint> ConsumableParamList { get; set; } = [];

    [JsonConverter(typeof(StringEnumConverter))]
    public GridFightConsumeTypeEnum ConsumableRule { get; set; }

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
        GameData.GridFightConsumablesData.TryAdd(ID, this);
    }
}