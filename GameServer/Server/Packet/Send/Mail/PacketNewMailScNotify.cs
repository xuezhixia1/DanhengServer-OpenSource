using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Mail;

public class PacketNewMailScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>NewMailScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketNewMailScNotify(int id) : base(CmdIds.NewMailScNotify)
    {
        var proto = new NewMailScNotify
        {
            MailIdList = { (uint)id }
        };

        SetData(proto);
    }
}