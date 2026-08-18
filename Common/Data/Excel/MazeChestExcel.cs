using EggLink.DanhengServer.Enums.Scene;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MazeChest.json")]
public class MazeChestExcel : ExcelResource
{
    public int WorldID { get; set; }
    public int ID { get; set; }

    [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
    public List<ChestTypeEnum> ChestType { get; set; } = [];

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
        GameData.MazeChestData.Add(ID, this);
    }
}