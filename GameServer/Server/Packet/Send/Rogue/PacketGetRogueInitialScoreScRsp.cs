using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketGetRogueInitialScoreScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetRogueInitialScoreScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetRogueInitialScoreScRsp(PlayerInstance player) : base(CmdIds.GetRogueInitialScoreScRsp)
    {
        var proto = new GetRogueInitialScoreScRsp
        {
            RogueScoreRewardInfo = player.RogueManager!.ToRewardProto()
        };

        SetData(proto);
    }
}