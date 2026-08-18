using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MessageContactsConfig.json")]
public class MessageContactsConfigExcel : ExcelResource
{
    public int ID { get; set; }

    [JsonIgnore] public List<MessageGroupConfigExcel> Groups { get; set; } = [];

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
        GameData.MessageContactsConfigData.Add(ID, this);
    }
}