using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketApplyFriendScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ApplyFriendScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketApplyFriendScRsp(Retcode ret, uint uid) : base(CmdIds.ApplyFriendScRsp)
    {
        var proto = new ApplyFriendScRsp
        {
            Retcode = (uint)ret,
            Uid = uid
        };

        SetData(proto);
    }
}