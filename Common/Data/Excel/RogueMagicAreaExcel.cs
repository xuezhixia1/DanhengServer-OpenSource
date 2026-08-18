using EggLink.DanhengServer.Enums.RogueMagic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMagicArea.json")]
public class RogueMagicAreaExcel : ExcelResource
{
    public int AreaID { get; set; }
    public int ExtraLayerID { get; set; }
    public List<int> LayerIDList { get; set; } = [];
    public List<int> DifficultyIDList { get; set; } = [];
    public int FirstReward { get; set; }
    public int AreaIndex { get; set; }
    public int UnlockID { get; set; }
    public bool IsHard { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public RogueMagicAreaGroupIDEnum AreaGroupID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return AreaID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueMagicAreaData.Add(AreaID, this);
    }
}