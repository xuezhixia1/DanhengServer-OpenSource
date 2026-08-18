using EggLink.DanhengServer.Data.Excel;
using EggLink.DanhengServer.GameServer.Game.Battle;
using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Proto.ServerSide;

namespace EggLink.DanhengServer.GameServer.Game.Challenge.Definitions;

public abstract class BaseChallengeInstance(PlayerInstance player, ChallengeDataPb data)
{
    public PlayerInstance Player { get; } = player;
    public ChallengeDataPb Data { get; } = data;

    /// <summary>
    /// 处理 <c>BattleStart</c> 事件。
    /// </summary>
    public virtual void OnBattleStart(BattleInstance battle)
    {
        battle.OnBattleEnd += OnBattleEnd;
    }

    /// <summary>
    /// 处理 <c>BattleEnd</c> 事件。
    /// </summary>
    public virtual async ValueTask OnBattleEnd(BattleInstance battle, PVEBattleResultCsReq req)
    {
        await ValueTask.CompletedTask;
    }

    /// <summary>
    /// 获取 <c>StageMonsters</c>。
    /// </summary>
    public abstract Dictionary<int, List<ChallengeConfigExcel.ChallengeMonsterInfo>> GetStageMonsters();

    /// <summary>
    /// 处理 <c>Update</c> 事件。
    /// </summary>
    public virtual void OnUpdate()
    {
    }
}