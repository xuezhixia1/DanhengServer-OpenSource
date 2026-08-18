using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Fight;

public class PacketFightGeneralScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>FightGeneralScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketFightGeneralScRsp(uint networkType) : base(CmdIds.FightGeneralScRsp)
    {
        var proto = new FightGeneralScRsp
        {
            NetworkMsgType = networkType
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>FightGeneralScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketFightGeneralScRsp(Retcode code) : base(CmdIds.FightGeneralScRsp)
    {
        var proto = new FightGeneralScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }
}