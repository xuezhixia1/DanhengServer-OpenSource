using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.GridFight.Component;

public abstract class BaseGridFightComponent(GridFightInstance inst)
{
    public GridFightInstance Inst { get; } = inst;
    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public abstract GridFightGameInfo ToProto();
}