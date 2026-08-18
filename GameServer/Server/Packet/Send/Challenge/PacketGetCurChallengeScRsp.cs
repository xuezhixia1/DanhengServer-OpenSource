using EggLink.DanhengServer.GameServer.Game.Challenge.Definitions;
using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Challenge;

public class PacketGetCurChallengeScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetCurChallengeScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetCurChallengeScRsp(PlayerInstance player) : base(CmdIds.GetCurChallengeScRsp)
    {
        var proto = new GetCurChallengeScRsp();

        if (player.ChallengeManager!.ChallengeInstance is BaseLegacyChallengeInstance inst)
        {
            proto.CurChallenge = inst.ToProto();
            Task.Run(async () =>
            {
                await player.LineupManager!.SetExtraLineup((ExtraLineupType)inst.GetCurrentExtraLineupType());
            }).Wait();
            var proto1 = player.LineupManager?.GetExtraLineup(ExtraLineupType.LineupChallenge)?.ToProto();
            if (proto1 != null)
                proto.LineupList.Add(proto1);

            var proto2 = player.LineupManager?.GetExtraLineup(ExtraLineupType.LineupChallenge2)?.ToProto();
            if (proto2 != null)
                proto.LineupList.Add(proto2);
        }
        else
        {
            proto.Retcode = 0;
        }

        SetData(proto);
    }
}