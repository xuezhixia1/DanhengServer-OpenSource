using EggLink.DanhengServer.Enums.Scene;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MazePlane.json", true)]
public class MazePlaneExcel : ExcelResource
{
    public int PlaneID { get; set; }
    public int WorldID { get; set; }
    public int StartFloorID { get; set; }
    public HashName PlaneName { get; set; } = new();

    [JsonConverter(typeof(StringEnumConverter))]
    public PlaneTypeEnum PlaneType { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return PlaneID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MazePlaneData.Add(PlaneID, this);
    }
}