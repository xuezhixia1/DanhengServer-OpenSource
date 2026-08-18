using EggLink.DanhengServer.Enums.Scene;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("InteractConfig.json")]
public class InteractConfigExcel : ExcelResource
{
    public int InteractID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public PropStateEnum SrcState { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public PropStateEnum TargetState { get; set; } = PropStateEnum.Closed;

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return InteractID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.InteractConfigData.Add(InteractID, this);
    }
}