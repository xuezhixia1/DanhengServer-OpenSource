using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketLeaveRogueScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>LeaveRogueScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketLeaveRogueScRsp(PlayerInstance player) : base(CmdIds.LeaveRogueScRsp)
    {
        var proto = new LeaveRogueScRsp
        {
            Lineup = player.LineupManager!.GetCurLineup()!.ToProto(),
            Scene = player.SceneInstance!.ToProto(),
            RogueGameInfo = player.RogueManager!.ToProto()
        };

        SetData(proto);
    }
}