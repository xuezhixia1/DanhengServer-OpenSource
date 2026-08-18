using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketDeleteBlacklistScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>DeleteBlacklistScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDeleteBlacklistScRsp(uint uid) : base(CmdIds.DeleteBlacklistScRsp)
    {
        var proto = new DeleteBlacklistScRsp
        {
            Uid = uid
        };

        SetData(proto);
    }
}