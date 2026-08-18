using EggLink.DanhengServer.Enums.Rogue;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueDLCBossDecay.json")]
public class RogueDLCBossDecayExcel : ExcelResource
{
    public int BossDecayID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public BossDecayEffectTypeEnum EffectType { get; set; }

    public List<int> EffectParamList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return BossDecayID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueDLCBossDecayData.Add(GetId(), this);
    }
}