using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketChessRogueUpdateAllowedSelectCellScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ChessRogueUpdateAllowedSelectCellScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketChessRogueUpdateAllowedSelectCellScNotify(int boardId, List<int> allowed) : base(
        CmdIds.ChessRogueUpdateAllowedSelectCellScNotify)
    {
        var proto = new ChessRogueUpdateAllowedSelectCellScNotify
        {
            BoardId = (uint)boardId
        };

        foreach (var cell in allowed) proto.AllowSelectCellIdList.Add((uint)cell);

        SetData(proto);
    }
}