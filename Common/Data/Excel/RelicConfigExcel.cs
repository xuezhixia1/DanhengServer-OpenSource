using EggLink.DanhengServer.Enums.Avatar;
using EggLink.DanhengServer.Enums.Item;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RelicConfig.json")]
public class RelicConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public int SetID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public RelicTypeEnum Type { get; set; }

    public int MainAffixGroup { get; set; }
    public int SubAffixGroup { get; set; }
    public int MaxLevel { get; set; }
    public int ExpType { get; set; }

    public int ExpProvide { get; set; }
    public int CoinCost { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public RarityEnum Rarity { get; set; }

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
        GameData.RelicConfigData[ID] = this;
    }
}