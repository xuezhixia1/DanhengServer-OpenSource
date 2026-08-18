namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueDialogueDynamicDisplay.json")]
public class RogueDialogueDynamicDisplayExcel : ExcelResource
{
    public int DisplayID { get; set; }
    public HashName ContentText { get; set; } = new();

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return DisplayID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueDialogueDynamicDisplayData.Add(DisplayID, this);
    }
}