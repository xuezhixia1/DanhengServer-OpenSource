using EggLink.DanhengServer.GameServer.Game.ChessRogue;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueEnterNextLayerScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueEnterNextLayerScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChessRogueEnterNextLayerScRsp(ChessRogueInstance rogue) : base(CmdIds.ChessRogueEnterNextLayerScRsp)
    {
        var proto = new ChessRogueEnterNextLayerScRsp
        {
            StageInfo = rogue.ToStageProto(),
            RogueGameInfo = rogue.ToRogueGameInfo()
        };

        SetData(proto);
    }
}