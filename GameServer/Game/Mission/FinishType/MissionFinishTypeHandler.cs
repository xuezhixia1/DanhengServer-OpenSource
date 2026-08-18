using EggLink.DanhengServer.Data.Config;
using EggLink.DanhengServer.Data.Excel;
using EggLink.DanhengServer.GameServer.Game.Player;

namespace EggLink.DanhengServer.GameServer.Game.Mission.FinishType;

public abstract class MissionFinishTypeHandler
{
    /// <summary>
    /// 处理 <c>MissionFinishType</c>。
    /// </summary>
    public abstract ValueTask HandleMissionFinishType(PlayerInstance player, SubMissionInfo info, object? arg);

    /// <summary>
    /// 处理 <c>QuestFinishType</c>。
    /// </summary>
    public abstract ValueTask HandleQuestFinishType(PlayerInstance player, QuestDataExcel quest, FinishWayExcel excel,
        object? arg);
}