using EggLink.DanhengServer.GameServer.Game.Battle;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.Scene.Entity;

public abstract class BaseGameEntity
{
    public abstract int EntityId { get; set; }
    public abstract int GroupId { get; set; }

    public List<SceneBuff> BuffList { get; set; } = [];

    /// <summary>
    /// 添加 <c>Buff</c>。
    /// </summary>
    public virtual ValueTask AddBuff(SceneBuff buff)
    {
        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// 应用 <c>Buff</c>。
    /// </summary>
    public virtual ValueTask ApplyBuff(BattleInstance instance)
    {
        return ValueTask.CompletedTask;
    }


    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public abstract SceneEntityInfo ToProto();
}