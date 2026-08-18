using EggLink.DanhengServer.GameServer.Game.ChessRogue.Dice;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueCheatRollScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueCheatRollScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChessRogueCheatRollScRsp(ChessRogueDiceInstance dice, int surfaceId) : base(
        CmdIds.ChessRogueCheatRollScRsp)
    {
        var proto = new ChessRogueCheatRollScRsp
        {
            RogueDiceInfo = dice.ToProto(),
            DiceSurfaceId = (uint)surfaceId
        };

        SetData(proto);
    }
}