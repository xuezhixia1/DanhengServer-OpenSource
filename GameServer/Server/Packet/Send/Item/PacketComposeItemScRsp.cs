using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Item;

public class PacketComposeItemScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ComposeItemScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketComposeItemScRsp() : base(CmdIds.ComposeItemScRsp)
    {
        var proto = new ComposeItemScRsp
        {
            Retcode = 1
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>ComposeItemScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketComposeItemScRsp(uint composeId, uint count, ItemData item) : base(CmdIds.ComposeItemScRsp)
    {
        var proto = new ComposeItemScRsp
        {
            ReturnItemList = new ItemList
            {
                ItemList_ = { item.ToProto() }
            },
            ComposeId = composeId,
            Count = count
        };

        SetData(proto);
    }
}