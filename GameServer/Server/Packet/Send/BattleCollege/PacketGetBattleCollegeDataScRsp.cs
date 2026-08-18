using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.BattleCollege;

public class PacketGetBattleCollegeDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetBattleCollegeDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetBattleCollegeDataScRsp(PlayerInstance player) : base(CmdIds.GetBattleCollegeDataScRsp)
    {
        var proto = new GetBattleCollegeDataScRsp();

        foreach (var id in player.BattleCollegeData?.FinishedCollegeIdList ?? [])
            proto.FinishedCollegeIdList.Add((uint)id);

        SetData(proto);
    }
}