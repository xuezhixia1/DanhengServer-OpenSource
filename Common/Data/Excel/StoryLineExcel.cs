using EggLink.DanhengServer.Enums.Mission;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("StoryLine.json")]
public class StoryLineExcel : ExcelResource
{
    public int StoryLineID { get; set; }
    public StoryLineCondition BeginCondition { get; set; } = new();
    public StoryLineCondition EndCondition { get; set; } = new();
    public int InitEntranceID { get; set; }
    public int InitGroupID { get; set; }
    public int InitAnchorID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return StoryLineID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.StoryLineData[StoryLineID] = this;
    }
}

public class StoryLineCondition
{
    [JsonConverter(typeof(StringEnumConverter))]
    public StoryLineConditionTypeEnum Type { get; set; } = new();

    public int Param { get; set; }
}