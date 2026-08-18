using EggLink.DanhengServer.Enums.Avatar;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("AvatarRelicRecommend.json")]
public class AvatarRelicRecommendExcel : ExcelResource
{
    public uint AvatarID { get; set; }
    public List<uint> Set4IDList { get; set; } = [];
    public List<uint> Set2IDList { get; set; } = [];
    public List<uint> ScoreRankList { get; set; } = [];
    public List<AvatarRelicRecommendMainAffix> PropertyList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)AvatarID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.AvatarRelicRecommendData.TryAdd(AvatarID, this);
    }
}

public class AvatarRelicRecommendMainAffix
{
    [JsonConverter(typeof(StringEnumConverter))]
    public RelicTypeEnum RelicType { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public AvatarPropertyTypeEnum PropertyType { get; set; }
}