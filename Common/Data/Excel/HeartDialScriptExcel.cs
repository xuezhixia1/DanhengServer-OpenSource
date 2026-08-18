using EggLink.DanhengServer.Enums.Mission;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("HeartDialScript.json")]
public class HeartDialScriptExcel : ExcelResource
{
    public int ScriptID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public HeartDialEmoTypeEnum DefaultEmoType { get; set; } = HeartDialEmoTypeEnum.Peace;

    [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
    public List<HeartDialStepTypeEnum> StepList { get; set; } = [];

    [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
    public List<HeartDialEmoTypeEnum> MissingEmoList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ScriptID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.HeartDialScriptData[ScriptID] = this;
    }
}