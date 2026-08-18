using EggLink.DanhengServer.Enums.Scene;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueWolfGunMiracleTarget.json")]
public class RogueWolfGunMiracleTargetExcel : ExcelResource
{
    public int MiracleID { get; set; }
    public int Basement { get; set; }
    public int LayerMiddle { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public GameModeTypeEnum GameMode { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MiracleID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueWolfGunMiracleTargetData.Add(MiracleID, this);
    }
}