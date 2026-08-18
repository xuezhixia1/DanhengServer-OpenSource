using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketSetFriendMarkScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SetFriendMarkScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetFriendMarkScRsp(uint uid, bool isMark) : base(CmdIds.SetFriendMarkScRsp)
    {
        var proto = new SetFriendMarkScRsp
        {
            Uid = uid,
            ADJGKCOKOLN = isMark
        };

        SetData(proto);
    }
}