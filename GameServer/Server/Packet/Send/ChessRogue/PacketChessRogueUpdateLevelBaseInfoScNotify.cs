using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueUpdateLevelBaseInfoScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueUpdateLevelBaseInfoScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketChessRogueUpdateLevelBaseInfoScNotify(ChessRogueLevelStatus status) : base(
        CmdIds.ChessRogueUpdateLevelBaseInfoScNotify)
    {
        var proto = new ChessRogueUpdateLevelBaseInfoScNotify
        {
            LevelStatus = status
        };

        SetData(proto);
    }
}