using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.SwitchHand;

public class PacketSwitchHandCoinUpdateScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SwitchHandCoinUpdateScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSwitchHandCoinUpdateScRsp(Retcode ret) : base(CmdIds.SwitchHandCoinUpdateScRsp)
    {
        var proto = new SwitchHandCoinUpdateScRsp
        {
            Retcode = (uint)ret
        };
        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>SwitchHandCoinUpdateScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSwitchHandCoinUpdateScRsp(uint coinNum) : base(CmdIds.SwitchHandCoinUpdateScRsp)
    {
        var proto = new SwitchHandCoinUpdateScRsp
        {
            HandCoinNum = coinNum
        };
        SetData(proto);
    }
}