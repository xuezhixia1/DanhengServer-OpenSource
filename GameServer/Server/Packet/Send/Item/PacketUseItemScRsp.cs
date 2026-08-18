using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Item;

public class PacketUseItemScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>UseItemScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketUseItemScRsp(Retcode retCode, uint itemId, uint count, List<ItemData>? returnItems) : base(
        CmdIds.UseItemScRsp)
    {
        var proto = new UseItemScRsp
        {
            Retcode = (uint)retCode,
            UseItemId = itemId,
            UseItemCount = count
        };

        if (returnItems != null)
        {
            proto.ReturnData = new ItemList();
            foreach (var item in returnItems) proto.ReturnData.ItemList_.Add(item.ToProto());
        }

        SetData(proto);
    }
}