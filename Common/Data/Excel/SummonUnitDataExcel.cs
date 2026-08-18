using EggLink.DanhengServer.Data.Config.SummonUnit;
using EggLink.DanhengServer.Enums.Avatar;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("SummonUnitData.json")]
public class SummonUnitDataExcel : ExcelResource
{
    public int ID { get; set; }
    public string JsonPath { get; set; } = "";

    [JsonConverter(typeof(StringEnumConverter))]
    public SummonUnitUniqueGroupEnum UniqueGroup { get; set; }

    public bool DestroyOnEnterBattle { get; set; }
    public bool RemoveMazeBuffOnDestroy { get; set; }

    public bool IsClient { get; set; }

    public SummonUnitConfigInfo? ConfigInfo { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.SummonUnitDataData[ID] = this;
    }
}