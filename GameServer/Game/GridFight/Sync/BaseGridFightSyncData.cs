using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.GridFight.Sync;

public abstract class BaseGridFightSyncData(GridFightSrc src, uint groupId = 0, params uint[] syncParams)
{
    public GridFightSrc Src { get; set; } = src;
    public uint GroupId { get; set; } = groupId;
    public uint[] SyncParams { get; set; } = syncParams;
    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public abstract GridFightSyncData ToProto();
}