using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Avatar;

public class PacketAddAvatarScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>AddAvatarScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketAddAvatarScNotify(int avatarId, bool isGacha) : base(CmdIds.AddAvatarScNotify)
    {
        var packet = new AddAvatarScNotify
        {
            BaseAvatarId = (uint)avatarId,
            IsNew = true,
            Src = isGacha ? AddAvatarSrcState.AddAvatarSrcGacha : AddAvatarSrcState.AddAvatarSrcNone
        };

        SetData(packet);
    }
}