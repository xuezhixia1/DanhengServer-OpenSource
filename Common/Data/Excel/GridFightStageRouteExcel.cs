using EggLink.DanhengServer.Enums.GridFight;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightStageRoute.json")]
public class GridFightStageRouteExcel : ExcelResource
{
    public uint SectionID { get; set; }
    public uint ChapterID { get; set; }
    public uint ID { get; set; }
    public uint StageID { get; set; }
    public uint IsAugment { get; set; }
    public uint NodeTemplateID { get; set; }
    public uint BasicGoldRewardNum { get; set; }
    public List<uint> PenaltyBonusRuleIDList { get; set; } = [];

    [JsonConverter(typeof(StringEnumConverter))]
    public GridFightNodeTypeEnum NodeType { get; set; }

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
        GameData.GridFightStageRouteData.TryAdd(ID, []);
        GameData.GridFightStageRouteData[ID][ChapterID << 8 | SectionID] = this;
    }
}