using EggLink.DanhengServer.GameServer.Game.ChessRogue.Dice;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueUpdateDiceInfoScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueUpdateDiceInfoScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketChessRogueUpdateDiceInfoScNotify(ChessRogueDiceInstance dice) : base(
        CmdIds.ChessRogueUpdateDiceInfoScNotify)
    {
        var proto = new ChessRogueUpdateDiceInfoScNotify
        {
            RogueDiceInfo = dice.ToProto()
        };

        SetData(proto);
    }
}