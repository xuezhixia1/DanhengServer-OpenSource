using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Lineup;

public class PacketExtraLineupDestroyNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ExtraLineupDestroyNotify</c> 协议包并写入数据。
    /// </summary>
    public PacketExtraLineupDestroyNotify(ExtraLineupType type) : base(CmdIds.ExtraLineupDestroyNotify)
    {
        var proto = new ExtraLineupDestroyNotify
        {
            ExtraLineupType = type
        };

        SetData(proto);
    }
}