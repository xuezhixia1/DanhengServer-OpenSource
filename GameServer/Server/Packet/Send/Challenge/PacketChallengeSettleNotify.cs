using EggLink.DanhengServer.GameServer.Game.Challenge.Definitions;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Challenge;

public class PacketChallengeSettleNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ChallengeSettleNotify</c> 协议包并写入数据。
    /// </summary>
    public PacketChallengeSettleNotify(BaseLegacyChallengeInstance challenge) : base(CmdIds.ChallengeSettleNotify)
    {
        var proto = new ChallengeSettleNotify
        {
            ChallengeId = (uint)challenge.Config.ID,
            IsWin = challenge.IsWin,
            ChallengeScore = challenge.GetScore1(),
            ScoreTwo = challenge.GetScore2(),
            Star = challenge.GetStars(),
            Reward = new ItemList()
        };

        SetData(proto);
    }
}