using EggLink.DanhengServer.Enums.Avatar;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("UpgradeAvatarEquipment.json")]
public class UpgradeAvatarEquipmentExcel : ExcelResource
{
    [JsonProperty("ELADHEIOONA")] public uint EquipmentId { get; set; }

    [JsonProperty("FJIFJPGEJID")]
    [JsonConverter(typeof(StringEnumConverter))]
    public AvatarBaseTypeEnum BaseType { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)BaseType;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.UpgradeAvatarEquipmentData.TryAdd(BaseType, this);
    }
}