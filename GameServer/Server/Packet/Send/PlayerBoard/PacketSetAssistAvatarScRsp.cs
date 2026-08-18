using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;
using Google.Protobuf.Collections;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.PlayerBoard;

public class PacketSetAssistAvatarScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SetAssistAvatarScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetAssistAvatarScRsp(RepeatedField<uint> avatarId) : base(CmdIds.SetAssistAvatarScRsp)
    {
        var proto = new SetAssistAvatarScRsp();
        proto.AvatarIdList.AddRange(avatarId);

        SetData(proto);
    }
}