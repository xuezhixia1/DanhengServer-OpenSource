namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTalkNameConfig.json")]
public class RogueTalkNameConfigExcel : ExcelResource
{
    public int TalkNameID { get; set; }
    public HashName Name { get; set; } = new();

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return TalkNameID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTalkNameConfigData.Add(TalkNameID, this);
    }
}