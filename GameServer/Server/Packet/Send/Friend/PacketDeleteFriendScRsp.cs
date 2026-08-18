using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketDeleteFriendScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>DeleteFriendScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDeleteFriendScRsp() : base(CmdIds.DeleteFriendScRsp)
    {
        var proto = new DeleteFriendScRsp();

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>DeleteFriendScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDeleteFriendScRsp(uint uid) : base(CmdIds.DeleteFriendScRsp)
    {
        var proto = new DeleteFriendScRsp
        {
            Uid = uid
        };

        SetData(proto);
    }
}