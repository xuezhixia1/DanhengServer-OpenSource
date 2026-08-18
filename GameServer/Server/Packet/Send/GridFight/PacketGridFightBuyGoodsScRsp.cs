using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.GridFight;

public class PacketGridFightBuyGoodsScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GridFightBuyGoodsScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGridFightBuyGoodsScRsp(Retcode retcode) : base(CmdIds.GridFightBuyGoodsScRsp)
    {
        var rsp = new GridFightBuyGoodsScRsp
        {
            Retcode = (uint)retcode
        };

        SetData(rsp);
    }
}