using EggLink.DanhengServer.Enums.Avatar;
using EggLink.DanhengServer.Enums.Quest;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MultiplePathAvatarConfig.json")]
public class MultiplePathAvatarConfigExcel : ExcelResource
{
    public List<Condition> UnlockConditions { get; set; } = [];
    public string ChangeConfigPath { get; set; } = "";

    [JsonConverter(typeof(StringEnumConverter))]
    public GenderTypeEnum Gender { get; set; }

    public int AvatarID { get; set; }
    public int BaseAvatarID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return AvatarID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MultiplePathAvatarConfigData.Add(AvatarID, this);
    }
}

public class Condition
{
    public string Param { get; set; } = "";
    public ConditionTypeEnum Type { get; set; }
}