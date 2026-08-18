using EggLink.DanhengServer.Enums.Rogue;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTurntable.json")]
public class RogueTurntableExcel : ExcelResource
{
    public int ParamGroupID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public RogueTurntableRewardLevelEnum RewardLevel { get; set; }

    public int PrepareTime { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ParamGroupID * 10 + (int)RewardLevel;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTurntableData.Add(GetId(), this);
    }
}