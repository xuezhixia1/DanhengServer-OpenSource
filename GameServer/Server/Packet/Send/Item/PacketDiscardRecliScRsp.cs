using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Item;

public class PacketDiscardRelicScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>DiscardRelicScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDiscardRelicScRsp(bool success, bool isDiscard) : base(CmdIds.DiscardRelicScRsp)
    {
        DiscardRelicScRsp proto = new();

        if (success) proto.IsDiscard = isDiscard;
        else proto.Retcode = (uint)Retcode.RetFail;

        SetData(proto);
    }
}