namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueDialogueOptionDisplay.json")]
public class RogueDialogueOptionDisplayExcel : ExcelResource
{
    public int OptionDisplayID { get; set; }
    public HashName OptionTitle { get; set; } = new();
    public HashName OptionDesc { get; set; } = new();

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return OptionDisplayID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueDialogueOptionDisplayData.Add(OptionDisplayID, this);
    }
}