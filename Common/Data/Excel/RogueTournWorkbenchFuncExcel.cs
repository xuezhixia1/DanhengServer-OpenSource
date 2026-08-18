using EggLink.DanhengServer.Enums.TournRogue;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournWorkbenchFunc.json")]
public class RogueTournWorkbenchFuncExcel : ExcelResource
{
    public int FuncID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public RogueTournWorkbenchFuncTypeEnum FuncType { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return FuncID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournWorkbenchFuncData.Add(FuncID, this);
    }
}