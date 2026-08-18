using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChallengePeak;

public class PacketSetChallengePeakBossHardModeScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SetChallengePeakBossHardModeScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetChallengePeakBossHardModeScRsp(uint groupId, bool isHard) : base(
        CmdIds.SetChallengePeakBossHardModeScRsp)
    {
        var proto = new SetChallengePeakBossHardModeScRsp
        {
            IsHard = isHard,
            PeakGroupId = groupId
        };

        SetData(proto);
    }
}