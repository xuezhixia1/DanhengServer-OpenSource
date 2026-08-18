using System.Text.RegularExpressions;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("BattleEventData.json")]
public partial class BattleEventDataExcel : ExcelResource
{
    public int BattleEventID { get; set; }
    public string Config { get; set; } = "";

    /// <summary>
    /// 生成或配置 <c>Config</c> 的正则表达式。
    /// </summary>
    [GeneratedRegex(@"(?<=Avatar_RogueBattleevent)(.*?)(?=_Config.json)")]
    private static partial Regex RegexConfig();

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return BattleEventID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        var match = RegexConfig().Match(Config);
        if (match.Success && int.TryParse(match.Value, out var rogueBuffType))
            GameData.RogueBattleEventData.TryAdd(rogueBuffType, this);
    }
}