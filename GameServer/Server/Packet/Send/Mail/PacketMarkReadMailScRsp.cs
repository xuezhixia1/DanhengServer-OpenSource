using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Mail;

public class PacketMarkReadMailScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>MarkReadMailScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketMarkReadMailScRsp(uint mailId) : base(CmdIds.MarkReadMailScRsp)
    {
        var proto = new MarkReadMailScRsp
        {
            Id = mailId
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>MarkReadMailScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketMarkReadMailScRsp(Retcode retcode) : base(CmdIds.MarkReadMailScRsp)
    {
        var proto = new MarkReadMailScRsp
        {
            Retcode = (uint)retcode
        };

        SetData(proto);
    }
}