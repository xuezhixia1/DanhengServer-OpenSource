using EggLink.DanhengServer.GameServer.Game.Player;

namespace EggLink.DanhengServer.GameServer.Game.Mission.FinishAction;

public abstract class MissionFinishActionHandler
{
    /// <summary>
    /// 执行当前处理器的核心处理流程。
    /// </summary>
    public abstract ValueTask OnHandle(List<int> @params, List<string> paramString, PlayerInstance player);
}