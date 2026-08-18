using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketGetFriendLoginInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetFriendLoginInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetFriendLoginInfoScRsp(List<int> friends) : base(CmdIds.GetFriendLoginInfoScRsp)
    {
        var proto = new GetFriendLoginInfoScRsp
        {
            FriendUidList = { friends.Select(x => (uint)x) }
        };

        SetData(proto);
    }
}