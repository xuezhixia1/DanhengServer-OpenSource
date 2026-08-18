namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMap.json")]
public class RogueMapExcel : ExcelResource
{
    public int RogueMapID { get; set; }
    public int SiteID { get; set; }
    public bool IsStart { get; set; }
    public double PosX { get; set; }
    public double PosY { get; set; }

    public List<int> NextSiteIDList { get; set; } = [];
    public List<int> LevelList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return RogueMapID * 1000 + SiteID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        if (GameData.RogueMapData.TryGetValue(RogueMapID, out var map))
            map.Add(SiteID, this);
        else
            GameData.RogueMapData.Add(RogueMapID, new Dictionary<int, RogueMapExcel> { { SiteID, this } });
    }
}