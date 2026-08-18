using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Lineup;

public class PacketChangeLineupLeaderScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChangeLineupLeaderScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChangeLineupLeaderScRsp(uint slot) : base(CmdIds.ChangeLineupLeaderScRsp)
    {
        var proto = new ChangeLineupLeaderScRsp
        {
            Slot = slot
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>ChangeLineupLeaderScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChangeLineupLeaderScRsp() : base(CmdIds.ChangeLineupLeaderScRsp)
    {
        var proto = new ChangeLineupLeaderScRsp
        {
            Retcode = 1
        };

        SetData(proto);
    }
}