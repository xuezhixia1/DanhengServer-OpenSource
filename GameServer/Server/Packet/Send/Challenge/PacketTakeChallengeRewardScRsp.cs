using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Challenge;

public class PacketTakeChallengeRewardScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>TakeChallengeRewardScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketTakeChallengeRewardScRsp(int groupId, List<TakenChallengeRewardInfo>? rewardInfos) : base(
        CmdIds.TakeChallengeRewardScRsp)
    {
        var proto = new TakeChallengeRewardScRsp();

        if (rewardInfos != null)
        {
            proto.GroupId = (uint)groupId;

            foreach (var rewardInfo in rewardInfos) proto.TakenRewardList.Add(rewardInfo);
        }
        else
        {
            proto.Retcode = 1;
        }

        SetData(proto);
    }
}