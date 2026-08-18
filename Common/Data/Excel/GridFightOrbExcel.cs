using EggLink.DanhengServer.Enums.GridFight;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightOrb.json")]
public class GridFightOrbExcel : ExcelResource
{
    public uint BonusID { get; set; }
    public uint OrbID { get; set; }
    public HashName OrbName { get; set; } = new();

    [JsonConverter(typeof(StringEnumConverter))]
    public GridFightOrbTypeEnum Type { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)OrbID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightOrbData.TryAdd(OrbID, this);
    }
}