using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueUpdateActionPointScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueUpdateActionPointScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketChessRogueUpdateActionPointScNotify(int actionPoint) : base(CmdIds.ChessRogueUpdateActionPointScNotify)
    {
        var proto = new ChessRogueUpdateActionPointScNotify
        {
            ActionPoint = actionPoint
        };

        SetData(proto);
    }
}