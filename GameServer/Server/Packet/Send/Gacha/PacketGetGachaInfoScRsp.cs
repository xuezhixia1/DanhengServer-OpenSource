using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Gacha;

public class PacketGetGachaInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetGachaInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetGachaInfoScRsp(PlayerInstance player) : base(CmdIds.GetGachaInfoScRsp)
    {
        SetData(player.GachaManager!.ToProto());
    }
}