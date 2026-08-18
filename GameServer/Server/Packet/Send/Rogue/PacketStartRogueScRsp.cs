using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketStartRogueScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>StartRogueScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketStartRogueScRsp(PlayerInstance player) : base(CmdIds.StartRogueScRsp)
    {
        var proto = new StartRogueScRsp
        {
            RogueGameInfo = player.RogueManager!.ToProto(),
            Lineup = player.LineupManager!.GetCurLineup()!.ToProto(),
            Scene = player.SceneInstance!.ToProto()
        };

        SetData(proto);
    }
}