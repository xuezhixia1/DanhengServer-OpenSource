using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketRefreshTriggerByClientScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>RefreshTriggerByClientScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketRefreshTriggerByClientScNotify(string triggerName, uint entityId, List<uint> targetIds) : base(
        CmdIds.RefreshTriggerByClientScNotify)
    {
        var rsp = new RefreshTriggerByClientScNotify
        {
            TriggerName = triggerName,
            TriggerEntityId = entityId,
            TriggerTargetIdList = { targetIds }
        };

        SetData(rsp);
    }
}