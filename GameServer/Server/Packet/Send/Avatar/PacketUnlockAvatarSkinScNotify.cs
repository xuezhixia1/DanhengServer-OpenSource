using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Avatar;

public class PacketUnlockAvatarSkinScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>UnlockAvatarSkinScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketUnlockAvatarSkinScNotify(int skinId) : base(CmdIds.UnlockAvatarSkinScNotify)
    {
        var proto = new UnlockAvatarSkinScNotify
        {
            SkinId = (uint)skinId
        };

        SetData(proto);
    }
}