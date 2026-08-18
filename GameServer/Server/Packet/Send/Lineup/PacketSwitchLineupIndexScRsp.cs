using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Lineup;

public class PacketSwitchLineupIndexScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SwitchLineupIndexScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSwitchLineupIndexScRsp(uint index) : base(CmdIds.SwitchLineupIndexScRsp)
    {
        var proto = new SwitchLineupIndexScRsp
        {
            Index = index
        };

        SetData(proto);
    }
}