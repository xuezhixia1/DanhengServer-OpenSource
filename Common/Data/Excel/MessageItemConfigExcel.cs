using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MessageItemConfig.json")]
public class MessageItemConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public List<int> NextItemIDList { get; set; } = [];
    public int SectionID { get; set; }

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
        GameData.MessageItemConfigData.Add(ID, this);
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        if (GameData.MessageSectionConfigData.TryGetValue(SectionID, out var value))
        {
            value.Items.Add(this);
            GroupID = value.GroupID;
        }
    }
}