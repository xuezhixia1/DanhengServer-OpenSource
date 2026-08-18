using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueStartScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueStartScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChessRogueStartScRsp(PlayerInstance player) : base(CmdIds.ChessRogueStartScRsp)
    {
        var proto = new ChessRogueStartScRsp
        {
            StageInfo = player.ChessRogueManager!.RogueInstance!.ToStageProto(),
            Info = player.ChessRogueManager!.RogueInstance!.ToRogueGameInfo()
        };

        SetData(proto);
    }
}