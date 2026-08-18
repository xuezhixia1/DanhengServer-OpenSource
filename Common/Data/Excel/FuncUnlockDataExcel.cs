using EggLink.DanhengServer.Enums.Quest;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("FuncUnlockData.json")]
public class FuncUnlockDataExcel : ExcelResource
{
    public int UnlockID { get; set; }
    public List<FuncUnlockCondition> Conditions { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return UnlockID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.FuncUnlockDataData[UnlockID] = this;
    }
}

public class FuncUnlockCondition
{
    [JsonConverter(typeof(StringEnumConverter))]
    public ConditionTypeEnum Type { get; set; }

    public string Param { get; set; } = string.Empty;
}