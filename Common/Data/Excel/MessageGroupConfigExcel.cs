namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MessageGroupConfig.json")]
public class MessageGroupConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public int MessageContactsID { get; set; }
    public List<int> MessageSectionIDList { get; set; } = [];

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
        GameData.MessageGroupConfigData.Add(ID, this);
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        GameData.MessageContactsConfigData[MessageContactsID].Groups.Add(this);
        MessageSectionIDList.ForEach(m =>
        {
            GameData.MessageSectionConfigData.TryGetValue(m, out var section);
            if (section != null) section.GroupID = ID;
        });
    }
}