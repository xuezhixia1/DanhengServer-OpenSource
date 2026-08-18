using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;

public class PacketReserveStaminaExchangeScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ReserveStaminaExchangeScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketReserveStaminaExchangeScRsp(uint amount) : base(CmdIds.ReserveStaminaExchangeScRsp)
    {
        var proto = new ReserveStaminaExchangeScRsp();

        if (amount > 0) proto.Num = amount;
        else proto.Retcode = (uint)Retcode.RetFail;

        SetData(proto);
    }
}