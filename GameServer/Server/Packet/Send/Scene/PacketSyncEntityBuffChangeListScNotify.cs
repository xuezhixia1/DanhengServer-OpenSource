using EggLink.DanhengServer.GameServer.Game.Scene;
using EggLink.DanhengServer.GameServer.Game.Scene.Entity;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketSyncEntityBuffChangeListScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncEntityBuffChangeListScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncEntityBuffChangeListScNotify(BaseGameEntity entity, SceneBuff buff) : base(
        CmdIds.SyncEntityBuffChangeListScNotify)
    {
        var proto = new SyncEntityBuffChangeListScNotify();
        var change = new EntityBuffChangeInfo
        {
            EntityId = (uint)entity.EntityId,
            BuffChangeInfo = buff.ToProto()
        };
        proto.EntityBuffChangeList.Add(change);

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>SyncEntityBuffChangeListScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncEntityBuffChangeListScNotify(BaseGameEntity entity, List<SceneBuff> buffs) : base(
        CmdIds.SyncEntityBuffChangeListScNotify)
    {
        var proto = new SyncEntityBuffChangeListScNotify();

        foreach (var buff in buffs)
        {
            var change = new EntityBuffChangeInfo
            {
                EntityId = (uint)entity.EntityId,
                RemoveBuffId = (uint)buff.BuffId
            };
            proto.EntityBuffChangeList.Add(change);
        }

        SetData(proto);
    }
}