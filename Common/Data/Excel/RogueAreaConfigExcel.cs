using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueAreaConfig.json")]
public class RogueAreaConfigExcel : ExcelResource
{
    public int RogueAreaID { get; set; }
    public int AreaProgress { get; set; }
    public int Difficulty { get; set; }
    public int FirstReward { get; set; }
    public Dictionary<int, int> ScoreMap { get; set; } = [];

    [JsonIgnore] public int MapId { get; set; }

    [JsonIgnore] public Dictionary<int, RogueMapExcel> RogueMaps { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return RogueAreaID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueAreaConfigData.Add(RogueAreaID, this);

        MapId = AreaProgress * 100 + Difficulty;
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        GameData.RogueMapData.TryGetValue(MapId, out var map);
        if (map != null) RogueMaps = map;
    }
}