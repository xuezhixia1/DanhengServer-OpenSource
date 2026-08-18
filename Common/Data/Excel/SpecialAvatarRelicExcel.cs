using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("SpecialAvatarRelic.json")]
public class SpecialAvatarRelicExcel : ExcelResource
{
    public int RelicPropertyType { get; set; }
    public List<SpecialAvatarRelicInfo> RelicIDList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return RelicPropertyType;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.SpecialAvatarRelicData[GetId()] = this;
    }
}

public class SpecialAvatarRelicInfo
{
    [JsonProperty("BDHIKPAMCJF")] public int RelicID { get; set; }

    [JsonProperty("PKAFFFBFJII")] public int RelicLevel { get; set; }
}