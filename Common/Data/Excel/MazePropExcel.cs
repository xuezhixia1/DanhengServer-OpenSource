using EggLink.DanhengServer.Enums.Scene;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MazeProp.json")]
public class MazePropExcel : ExcelResource
{
    public bool IsDoor;

    public bool IsHpRecover;
    public bool IsMpRecover;
    public int ID { get; set; }
    public HashName PropName { get; set; } = new();
    public string JsonPath { get; set; } = "";

    [JsonConverter(typeof(StringEnumConverter))]
    public PropTypeEnum PropType { get; set; }

    [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
    public List<PropStateEnum> PropStateList { get; set; } = [];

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
        if (JsonPath != "")
        {
            if (JsonPath.Contains("MPBox") || JsonPath.Contains("MPRecover"))
                IsMpRecover = true;
            else if (JsonPath.Contains("HPBox") || JsonPath.Contains("HPRecover"))
                IsHpRecover = true;
            else if (JsonPath.Contains("_Door_")) IsDoor = true;
        }

        GameData.MazePropData.Add(ID, this);
    }
}