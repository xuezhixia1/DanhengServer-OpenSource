using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketQuitRogueScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>QuitRogueScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketQuitRogueScRsp(PlayerInstance player) : base(CmdIds.QuitRogueScRsp)
    {
        var proto = new QuitRogueScRsp
        {
            RogueGameInfo = player.RogueManager!.ToProto()
        };

        SetData(proto);
    }
}