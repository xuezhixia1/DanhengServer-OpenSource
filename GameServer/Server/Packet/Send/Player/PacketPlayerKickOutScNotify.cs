using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;

public class PacketPlayerKickOutScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>PlayerKickOutScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerKickOutScNotify() : base(CmdIds.PlayerKickOutScNotify)
    {
        var proto = new PlayerKickOutScNotify
        {
            KickType = PlayerKickOutScNotify.Types.KickType.KickSqueezed
        };
        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerKickOutScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerKickOutScNotify(PlayerKickOutScNotify.Types.KickType type, BlackInfo? info = null) : base(CmdIds.PlayerKickOutScNotify)
    {
        var proto = new PlayerKickOutScNotify
        {
            KickType = type
        };

        if (info != null) proto.BlackInfo = info;

        SetData(proto);
    }
}