using EggLink.DanhengServer.Data.Config;
using EggLink.DanhengServer.Data.Excel;
using EggLink.DanhengServer.Enums.Mission;
using EggLink.DanhengServer.GameServer.Game.Player;

namespace EggLink.DanhengServer.GameServer.Game.Mission.FinishType.Handler;

[MissionFinishType(MissionFinishTypeEnum.AvatarRankUp)]
public class MissionHandlerAvatarRankUp : MissionFinishTypeHandler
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
        foreach (var avatarId in excel.ParamIntList)
        {
            var avatar = player.AvatarManager?.GetFormalAvatar(avatarId);
            if (avatar != null && avatar.GetPathInfo(avatarId)?.Rank > 0)
                await player.QuestManager!.AddQuestProgress(quest.QuestID, 1);
        }
    }
}