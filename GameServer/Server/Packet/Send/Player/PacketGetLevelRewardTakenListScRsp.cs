using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;

public class PacketGetLevelRewardTakenListScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetLevelRewardTakenListScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetLevelRewardTakenListScRsp(PlayerInstance player) : base(CmdIds.GetLevelRewardTakenListScRsp)
    {
        var proto = new GetLevelRewardTakenListScRsp
        {
            LevelRewardTakenList = { player.Data.TakenLevelReward.Select(x => (uint)x) }
        };

        SetData(proto);
    }
}