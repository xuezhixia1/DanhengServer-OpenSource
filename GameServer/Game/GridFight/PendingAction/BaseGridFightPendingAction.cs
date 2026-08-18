using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.GridFight.PendingAction;

public abstract class BaseGridFightPendingAction(GridFightInstance inst)
{
    public GridFightInstance Inst { get; set; } = inst;
    public uint QueuePosition { get; set; }
    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public abstract GridFightPendingAction ToProto();
}