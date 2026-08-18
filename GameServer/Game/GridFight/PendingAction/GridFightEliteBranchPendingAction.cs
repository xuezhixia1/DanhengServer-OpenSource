using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.GridFight.PendingAction;

public class GridFightEliteBranchPendingAction(GridFightInstance inst) : BaseGridFightPendingAction(inst)
{
    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public override GridFightPendingAction ToProto()
    {
        return new GridFightPendingAction
        {
            EliteBranchAction = new GridFightEliteBranchActionInfo(),
            QueuePosition = QueuePosition
        };
    }
}