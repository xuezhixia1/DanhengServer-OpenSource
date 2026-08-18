using EggLink.DanhengServer.GameServer.Game.ChessRogue.Dice;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueConfirmRollScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueConfirmRollScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChessRogueConfirmRollScRsp(ChessRogueDiceInstance dice) : base(CmdIds.ChessRogueConfirmRollScRsp)
    {
        var proto = new ChessRogueConfirmRollScRsp
        {
            RogueDiceInfo = dice.ToProto()
        };

        SetData(proto);
    }
}