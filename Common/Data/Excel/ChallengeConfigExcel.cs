using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ChallengeMazeConfig.json,ChallengeStoryMazeConfig.json,ChallengeBossMazeConfig.json",
    true)]
public class ChallengeConfigExcel : ExcelResource
{
    [JsonIgnore] public ChallengeBossExtraExcel? BossExcel;

    [JsonIgnore] public ChallengeStoryExtraExcel? StoryExcel;

    // General item data
    public int ID { get; set; }
    public int GroupID { get; set; }
    public int MapEntranceID { get; set; }
    public int MapEntranceID2 { get; set; }
    public int StageNum { get; set; }
    public int ChallengeCountDown { get; set; }
    public int MazeBuffID { get; set; }
    public uint Floor { get; set; }

    public List<int>? ChallengeTargetID { get; set; } = [];

    public int MazeGroupID1 { get; set; }
    public List<int>? ConfigList1 { get; set; } = [];
    public List<int>? NpcMonsterIDList1 { get; set; } = [];
    public List<int>? EventIDList1 { get; set; } = [];

    public int MazeGroupID2 { get; set; }
    public List<int>? ConfigList2 { get; set; } = [];
    public List<int>? NpcMonsterIDList2 { get; set; } = [];
    public List<int>? EventIDList2 { get; set; } = [];

    [JsonIgnore] public Dictionary<int, List<ChallengeMonsterInfo>> ChallengeMonsters1 { get; set; } = new();

    [JsonIgnore] public Dictionary<int, List<ChallengeMonsterInfo>> ChallengeMonsters2 { get; set; } = new();

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ID;
    }

    /// <summary>
    /// 判断是否为 <c>Story</c>。
    /// </summary>
    public bool IsStory()
    {
        return StoryExcel != null;
    }

    /// <summary>
    /// 判断是否为 <c>Boss</c>。
    /// </summary>
    public bool IsBoss()
    {
        return BossExcel != null;
    }

    /// <summary>
    /// 设置 <c>StoryExcel</c>。
    /// </summary>
    public void SetStoryExcel(ChallengeStoryExtraExcel storyExcel)
    {
        StoryExcel = storyExcel;
        ChallengeCountDown = (int)storyExcel.TurnLimit;
    }

    /// <summary>
    /// 设置 <c>BossExcel</c>。
    /// </summary>
    public void SetBossExcel(ChallengeBossExtraExcel bossExcel)
    {
        BossExcel = bossExcel;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        // Cache challenge monsters
        for (var i = 0; i < ConfigList1?.Count; i++)
        {
            if (ConfigList1[i] == 0) break;

            var monster = new ChallengeMonsterInfo(ConfigList1[i], NpcMonsterIDList1![i], EventIDList1![i]);
            ChallengeMonsters1.TryAdd(MazeGroupID1, []);
            ChallengeMonsters1[MazeGroupID1].Add(monster);
        }

        for (var i = 0; i < ConfigList2?.Count; i++)
        {
            if (ConfigList2[i] == 0) break;

            var monster = new ChallengeMonsterInfo(ConfigList2[i], NpcMonsterIDList2![i], EventIDList2![i]);
            ChallengeMonsters2.TryAdd(MazeGroupID2, []);
            ChallengeMonsters2[MazeGroupID2].Add(monster);
        }

        ConfigList1 = null;
        NpcMonsterIDList1 = null;
        EventIDList1 = null;
        ConfigList2 = null;
        NpcMonsterIDList2 = null;
        EventIDList2 = null;

        GameData.ChallengeConfigData[ID] = this;
    }

    [method: JsonConstructor]
    public class ChallengeMonsterInfo(int configId, int npcMonsterId, int eventId)
    {
        public int ConfigId = configId;
        public int EventId = eventId;
        public int NpcMonsterId = npcMonsterId;
    }
}