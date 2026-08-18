using EggLink.DanhengServer.Data.Config;
using EggLink.DanhengServer.Data.Excel;
using EggLink.DanhengServer.Enums.Mission;
using EggLink.DanhengServer.GameServer.Game.Player;

namespace EggLink.DanhengServer.GameServer.Game.Mission.FinishType.Handler;

[MissionFinishType(MissionFinishTypeEnum.AnyEquipmentPromoteCnt)]
public class MissionHandlerAnyEquipmentPromoteCnt : MissionFinishTypeHandler
{
    /// <summary>
    /// 处理 <c>MissionFinishType</c>。
    /// </summary>
    public override async ValueTask HandleMissionFinishType(PlayerInstance player, SubMissionInfo info, object? arg)
    {
        // this type wont be used in mission
        await ValueTask.CompletedTask;
    }

    /// <summary>
    /// 处理 <c>QuestFinishType</c>。
    /// </summary>
    public override async ValueTask HandleQuestFinishType(PlayerInstance player, QuestDataExcel quest,
        FinishWayExcel excel, object? arg)
    {
        var promoteCount = 0;
        foreach (var equipment in player.InventoryManager?.Data.EquipmentItems ?? [])
            promoteCount += equipment.Promotion - 1;
        await player.QuestManager!.UpdateQuestProgress(quest.QuestID, promoteCount);
    }
}