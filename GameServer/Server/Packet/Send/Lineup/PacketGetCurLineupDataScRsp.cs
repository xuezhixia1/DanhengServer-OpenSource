using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Lineup;

public class PacketGetCurLineupDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetCurLineupDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetCurLineupDataScRsp(PlayerInstance player) : base(CmdIds.GetCurLineupDataScRsp)
    {
        var data = new GetCurLineupDataScRsp
        {
            Lineup = player.LineupManager?.GetCurLineup()?.ToProto() ?? new LineupInfo()
        };

        SetData(data);
    }
}