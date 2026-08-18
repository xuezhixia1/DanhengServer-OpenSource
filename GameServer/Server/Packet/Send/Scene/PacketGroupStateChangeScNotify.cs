using EggLink.DanhengServer.Enums.Scene;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketGroupStateChangeScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>GroupStateChangeScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketGroupStateChangeScNotify(int entryId, int groupId, PropStateEnum propState) : base(
        CmdIds.GroupStateChangeScNotify)
    {
        var notify = new GroupStateChangeScNotify
        {
            GroupStateInfo = new GroupStateInfo
            {
                EntryId = (uint)entryId,
                GroupId = (uint)groupId,
                GroupState = (uint)propState
            }
        };

        SetData(notify);
    }
}