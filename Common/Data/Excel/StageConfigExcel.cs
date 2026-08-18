using System.Numerics;
using EggLink.DanhengServer.Proto;
using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("StageConfig.json,StageTestConfig.json", true)]
public class StageConfigExcel : ExcelResource
{
    public int StageID { get; set; } = 0;
    public HashName StageName { get; set; } = new();
    public List<StageMonsterList> MonsterList { get; set; } = [];
    public List<StageConfigInfo> StageConfigData { get; set; } = [];
    public List<int> TrialAvatarList { get; set; } = [];


    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return StageID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.StageConfigData.TryAdd(StageID, this);
    }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public List<SceneMonsterWave> ToProto()
    {
        var result = new List<SceneMonsterWave>();
        var waveId = 1;
        foreach (var monsters in MonsterList)
        {
            var proto = new SceneMonsterWave
            {
                BattleWaveId = (uint)waveId++,
                BattleStageId = (uint)StageID
            };

            if (monsters.Monster0 != 0)
                proto.MonsterList.Add(new SceneMonster
                {
                    MonsterId = (uint)monsters.Monster0
                });


            if (monsters.Monster1 != 0)
                proto.MonsterList.Add(new SceneMonster
                {
                    MonsterId = (uint)monsters.Monster1
                });

            if (monsters.Monster2 != 0)
                proto.MonsterList.Add(new SceneMonster
                {
                    MonsterId = (uint)monsters.Monster2
                });

            if (monsters.Monster3 != 0)
                proto.MonsterList.Add(new SceneMonster
                {
                    MonsterId = (uint)monsters.Monster3
                });

            if (monsters.Monster4 != 0)
                proto.MonsterList.Add(new SceneMonster
                {
                    MonsterId = (uint)monsters.Monster4
                });

            proto.MonsterParam = new SceneMonsterWaveParam();
            result.Add(proto);
        }

        return result;
    }
}

public class StageConfigInfo
{
    [JsonProperty("HEIKKHLKMOA")] public string Key { get; set; } = "";
    [JsonProperty("MBMDOCJIMEJ")] public string Value { get; set; } = "";
}

public class StageMonsterList
{
    public int Monster0 { get; set; } = 0;
    public int Monster1 { get; set; } = 0;
    public int Monster2 { get; set; } = 0;
    public int Monster3 { get; set; } = 0;
    public int Monster4 { get; set; } = 0;
}

public class HashName
{
    public BigInteger Hash { get; set; } = 0;
}