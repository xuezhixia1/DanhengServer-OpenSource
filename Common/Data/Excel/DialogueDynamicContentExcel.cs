using EggLink.DanhengServer.Enums.Rogue;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("DialogueDynamicContent.json")]
public class DialogueDynamicContentExcel : ExcelResource
{
    public int DynamicContentID { get; set; }
    public int ArgID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public DialogueDynamicParamTypeEnum DynamicParamType { get; set; }

    public List<int> DynamicParamList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return DynamicContentID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        if (GameData.DialogueDynamicContentData.TryGetValue(DynamicContentID, out var value))
            value.Add(ArgID, this);
        else
            GameData.DialogueDynamicContentData.Add(DynamicContentID,
                new Dictionary<int, DialogueDynamicContentExcel> { { ArgID, this } });
    }
}