using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;

public class PacketAvatarPathChangedNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>AvatarPathChangedNotify</c> 协议包并写入数据。
    /// </summary>
    public PacketAvatarPathChangedNotify(uint baseAvatarId, MultiPathAvatarType type) : base(
        CmdIds.AvatarPathChangedNotify)
    {
        var proto = new AvatarPathChangedNotify
        {
            BaseAvatarId = baseAvatarId,
            CurMultiPathAvatarType = type
        };

        SetData(proto);
    }
}