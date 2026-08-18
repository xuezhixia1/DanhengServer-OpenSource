using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Avatar;

public class PacketSetAvatarEnhancedIdScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SetAvatarEnhancedIdScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetAvatarEnhancedIdScRsp(Retcode retcode) : base(CmdIds.SetAvatarEnhancedIdScRsp)
    {
        var proto = new SetAvatarEnhancedIdScRsp
        {
            Retcode = (uint)retcode
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>SetAvatarEnhancedIdScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetAvatarEnhancedIdScRsp(uint avatarId, int enhanceId) : base(CmdIds.SetAvatarEnhancedIdScRsp)
    {
        var proto = new SetAvatarEnhancedIdScRsp
        {
            CurEnhanceId = (uint)enhanceId,
            SetTargetAvatarId = avatarId
        };

        SetData(proto);
    }
}