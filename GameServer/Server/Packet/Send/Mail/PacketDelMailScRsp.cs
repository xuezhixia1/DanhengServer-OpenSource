using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Mail;

public class PacketDelMailScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>DelMailScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDelMailScRsp(List<uint> ids) : base(CmdIds.DelMailScRsp)
    {
        var proto = new DelMailScRsp
        {
            IdList = { ids }
        };

        SetData(proto);
    }
}