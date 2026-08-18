using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMiracle.json")]
public class RogueMiracleExcel : ExcelResource
{
    public int MiracleID { get; set; }
    public int MiracleDisplayID { get; set; }
    public int UnlockHandbookMiracleID { get; set; }

    [JsonIgnore] public HashName MiracleName { get; set; } = new();

    [JsonIgnore] public string? Name { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MiracleID;
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        if (MiracleDisplayID != 0)
            MiracleName = GameData.RogueMiracleDisplayData[MiracleDisplayID].MiracleName;
        GameData.RogueMiracleData[MiracleID] = this;
    }
}