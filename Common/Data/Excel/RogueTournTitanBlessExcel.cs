using EggLink.DanhengServer.Enums.TournRogue;
using EggLink.DanhengServer.Proto;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournTitanBless.json")]
public class RogueTournTitanBlessExcel : ExcelResource
{
    public int TitanBlessID { get; set; }
    public int MazeBuffID { get; set; }
    public int TitanBlessLevel { get; set; }
    public int BlessRatio { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public RogueTitanTypeEnum TitanType { get; set; }

    [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
    public List<RogueTitanCategoryEnum> BlessBattleDisplayCategoryList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return TitanBlessID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournTitanBlessData.Add(TitanBlessID, this);
    }

    /// <summary>
    /// 将当前对象转换为 <c>ResultProto</c>。
    /// </summary>
    public RogueCommonActionResult ToResultProto(RogueCommonActionResultSourceType select)
    {
        return new RogueCommonActionResult
        {
            Source = select,
            RogueAction = new RogueCommonActionResultData
            {
                TitanBlessEvent = new RogueTitanBlessEvent
                {
                    EventUniqueId = (uint)TitanBlessID
                }
            }
        };
    }
}