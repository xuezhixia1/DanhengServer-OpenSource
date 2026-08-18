using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Gacha;

public class PacketDoGachaScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>DoGachaScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDoGachaScRsp(DoGachaScRsp rsp) : base(CmdIds.DoGachaScRsp)
    {
        SetData(rsp);
    }

    /// <summary>
    /// 构造 <c>DoGachaScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDoGachaScRsp() : base(CmdIds.DoGachaScRsp)
    {
        var rsp = new DoGachaScRsp
        {
            Retcode = 1
        };
        SetData(rsp);
    }
}