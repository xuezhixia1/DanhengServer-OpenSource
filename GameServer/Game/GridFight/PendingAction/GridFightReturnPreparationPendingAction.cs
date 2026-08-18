using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.GridFight.PendingAction;

public class GridFightReturnPreparationPendingAction(GridFightInstance inst) : BaseGridFightPendingAction(inst)
{
    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public override GridFightPendingAction ToProto()
    {
        return new GridFightPendingAction
        {
            ReturnPreparationAction = new GridFightReturnPreparationActionInfo(),
            QueuePosition = QueuePosition
        };
    }
}