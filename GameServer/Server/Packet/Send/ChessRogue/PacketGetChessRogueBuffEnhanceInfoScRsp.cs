using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ChessRogue;

public class PacketGetChessRogueBuffEnhanceInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetChessRogueBuffEnhanceInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetChessRogueBuffEnhanceInfoScRsp(PlayerInstance player) : base(CmdIds
        .GetChessRogueBuffEnhanceInfoScRsp)
    {
        var proto = new GetChessRogueBuffEnhanceInfoScRsp();
        if (player.ChessRogueManager!.RogueInstance == null)
        {
            proto.Retcode = 1;
            SetData(proto);
            return;
        }

        proto.BuffEnhanceInfo = player.ChessRogueManager.RogueInstance!.ToChessEnhanceInfo();

        SetData(proto);
    }
}