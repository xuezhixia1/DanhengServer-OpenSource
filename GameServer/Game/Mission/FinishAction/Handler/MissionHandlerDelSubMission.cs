using EggLink.DanhengServer.Enums.Mission;
using EggLink.DanhengServer.GameServer.Game.Player;

namespace EggLink.DanhengServer.GameServer.Game.Mission.FinishAction.Handler;

[MissionFinishAction(FinishActionTypeEnum.delSubMission)]
public class MissionHandlerDelSubMission : MissionFinishActionHandler
{
    /// <summary>
    /// 执行当前处理器的核心处理流程。
    /// </summary>
    public override async ValueTask OnHandle(List<int> @params, List<string> paramString, PlayerInstance player)
    {
        if (@params.Count < 1) return;

        foreach (var subMissionId in @params)
        {
            await player.MissionManager!.AcceptSubMission(subMissionId);
            await player.MissionManager!.FinishSubMission(subMissionId);
        }
    }
}