using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketSetFriendRemarkNameScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SetFriendRemarkNameScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetFriendRemarkNameScRsp(uint uid, string remarkName)
        : base(CmdIds.SetFriendRemarkNameScRsp)
    {
        var proto = new SetFriendRemarkNameScRsp
        {
            Uid = uid,
            RemarkName = remarkName
        };

        SetData(proto);
    }
}