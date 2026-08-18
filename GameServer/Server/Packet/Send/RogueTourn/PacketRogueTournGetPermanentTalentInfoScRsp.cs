using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueTourn;

public class PacketRogueTournGetPermanentTalentInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueTournGetPermanentTalentInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueTournGetPermanentTalentInfoScRsp(PlayerInstance player) : base(
        CmdIds.RogueTournGetPermanentTalentInfoScRsp)
    {
        var proto = new RogueTournGetPermanentTalentInfoScRsp
        {
            PermanentInfo = player.RogueTournManager!.ToPermanentTalentProto()
        };

        SetData(proto);
    }
}