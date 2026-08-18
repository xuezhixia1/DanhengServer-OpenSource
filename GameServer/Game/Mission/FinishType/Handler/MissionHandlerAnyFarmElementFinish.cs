using EggLink.DanhengServer.Data.Config;
using EggLink.DanhengServer.Data.Excel;
using EggLink.DanhengServer.Enums.Mission;
using EggLink.DanhengServer.GameServer.Game.Battle;
using EggLink.DanhengServer.GameServer.Game.Player;

namespace EggLink.DanhengServer.GameServer.Game.Mission.FinishType.Handler;

[MissionFinishType(MissionFinishTypeEnum.AnyFarmElementFinish)]
public class MissionHandlerAnyFarmElementFinish : MissionFinishTypeHandler
{
    /// <summary>
    /// 处理 <c>MissionFinishType</c>。
    /// </summary>
    public override async ValueTask HandleMissionFinishType(PlayerInstance player, SubMissionInfo info, object? arg)
    {
        if (arg is BattleInstance battle && battle.MappingInfoId > 0)
            await player.MissionManager!.FinishSubMission(info.ID);
    }

    /// <summary>
    /// 处理 <c>QuestFinishType</c>。
    /// </summary>
    public override async ValueTask HandleQuestFinishType(PlayerInstance player, QuestDataExcel quest,
        FinishWayExcel excel, object? arg)
    {
        if (arg is BattleInstance battle && battle.MappingInfoId > 0)
            await player.QuestManager!.AddQuestProgress(quest.QuestID, 1);
    }
}