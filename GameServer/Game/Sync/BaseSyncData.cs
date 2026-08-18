using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.Sync;

public abstract class BaseSyncData
{
    /// <summary>
    /// 同步 <c>Data</c>。
    /// </summary>
    public abstract void SyncData(in PlayerSyncScNotify notify);
}