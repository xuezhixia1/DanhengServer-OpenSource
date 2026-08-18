using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Chat;

public class PacketRevcMsgScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>RevcMsgScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketRevcMsgScNotify(uint toUid, uint fromUid, string msg) : base(CmdIds.RevcMsgScNotify)
    {
        var proto = new RevcMsgScNotify
        {
            ChatType = ChatType.Private,
            SourceUid = fromUid,
            TargetUid = toUid,
            MessageText = msg,
            MessageType = MsgType.CustomText
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>RevcMsgScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketRevcMsgScNotify(uint toUid, uint fromUid, uint extraId) : base(CmdIds.RevcMsgScNotify)
    {
        var proto = new RevcMsgScNotify
        {
            ChatType = ChatType.Private,
            SourceUid = fromUid,
            TargetUid = toUid,
            ExtraId = extraId,
            MessageType = MsgType.Emoji
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>RevcMsgScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketRevcMsgScNotify(uint toUid, uint fromUid, LobbyInviteInfo info) : base(CmdIds.RevcMsgScNotify)
    {
        var proto = new RevcMsgScNotify
        {
            ChatType = ChatType.Private,
            SourceUid = fromUid,
            TargetUid = toUid,
            InviteInfo = info,
            MessageType = MsgType.Invite
        };

        SetData(proto);
    }
}