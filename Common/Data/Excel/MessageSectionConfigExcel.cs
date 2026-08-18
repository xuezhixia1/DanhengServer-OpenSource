using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MessageSectionConfig.json")]
public class MessageSectionConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public List<int> StartMessageItemIDList { get; set; } = [];
    public bool IsPerformMessage { get; set; }
    public int MainMissionLink { get; set; }

    [JsonIgnore] public List<MessageItemConfigExcel> Items { get; set; } = [];

    [JsonIgnore] public int GroupID { get; set; }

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
        GameData.MessageSectionConfigData.Add(ID, this);
    }
}