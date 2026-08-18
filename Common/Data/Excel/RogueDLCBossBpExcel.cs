using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueDLCBossBp.json")]
public class RogueDLCBossBpExcel : ExcelResource
{
    public int BossBpID { get; set; }
    public List<BossAndFloorInfo> MonsterAndFloorList { get; set; } = [];
    public List<int> BossDecayList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return BossBpID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueDLCBossBpData.Add(BossBpID, this);
    }
}

public class BossAndFloorInfo
{
    [JsonProperty("LKPOGAKCEMO")] public int MonsterId { get; set; }
}