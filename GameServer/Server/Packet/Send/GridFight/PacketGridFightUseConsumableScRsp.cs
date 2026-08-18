using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.GridFight;

public class PacketGridFightUseConsumableScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GridFightUseConsumableScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGridFightUseConsumableScRsp(Retcode ret) : base(CmdIds.GridFightUseConsumableScRsp)
    {
        var proto = new GridFightUseConsumableScRsp
        {
            Retcode = (uint)ret
        };

        SetData(proto);
    }
}