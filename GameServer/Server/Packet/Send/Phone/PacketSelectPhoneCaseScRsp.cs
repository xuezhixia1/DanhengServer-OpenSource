using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Phone;

public class PacketSelectPhoneCaseScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SelectPhoneCaseScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSelectPhoneCaseScRsp(uint id) : base(CmdIds.SelectPhoneCaseScRsp)
    {
        var proto = new SelectPhoneCaseScRsp
        {
            CurPhoneCase = id
        };

        SetData(proto);
    }
}