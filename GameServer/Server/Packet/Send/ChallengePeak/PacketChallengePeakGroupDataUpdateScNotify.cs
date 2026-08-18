using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChallengePeak;

public class PacketChallengePeakGroupDataUpdateScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ChallengePeakGroupDataUpdateScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketChallengePeakGroupDataUpdateScNotify(ChallengePeakLevelInfo info) : base(
        CmdIds.ChallengePeakGroupDataUpdateScNotify)
    {
        var proto = new ChallengePeakGroupDataUpdateScNotify
        {
            UpdatePeakData = info
        };

        SetData(proto);
    }
}