using EggLink.DanhengServer.Enums.Quest;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("QuestData.json")]
public class QuestDataExcel : ExcelResource
{
    public int QuestID { get; set; }
    public int QuestType { get; set; }
    public HashName QuestTitle { get; set; } = new();
    public int RewardID { get; set; }
    public int FinishWayID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public QuestUnlockTypeEnum UnlockType { get; set; }

    public List<int> UnlockParamList { get; set; } = [];


    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return QuestID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.QuestDataData.Add(QuestID, this);
    }
}