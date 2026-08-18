using EggLink.DanhengServer.Enums.TournRogue;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournTitanType.json")]
public class RogueTournTitanTypeExcel : ExcelResource
{
    [JsonConverter(typeof(StringEnumConverter))]
    public RogueTitanTypeEnum RogueTitanType { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public RogueTitanCategoryEnum RogueTitanCategory { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)RogueTitanType;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournTitanTypeData.Add(RogueTitanType, this);
    }
}