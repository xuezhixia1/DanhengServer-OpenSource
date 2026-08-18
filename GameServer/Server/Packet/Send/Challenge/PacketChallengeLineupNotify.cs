using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Challenge;

public class PacketChallengeLineupNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ChallengeLineupNotify</c> 协议包并写入数据。
    /// </summary>
    public PacketChallengeLineupNotify(ExtraLineupType type) : base(CmdIds.ChallengeLineupNotify)
    {
        var proto = new ChallengeLineupNotify
        {
            ExtraLineupType = type
        };

        SetData(proto);
    }
}