using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Phone;

public class PacketSetPersonalCardScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SetPersonalCardScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetPersonalCardScRsp(uint id) : base(CmdIds.SetPersonalCardScRsp)
    {
        var proto = new SetPersonalCardScRsp
        {
            PersonalCardId = id
        };

        SetData(proto);
    }
}