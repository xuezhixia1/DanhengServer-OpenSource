using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketScenePlaneEventScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ScenePlaneEventScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketScenePlaneEventScNotify(ItemData item) : this([item])
    {
    }

    /// <summary>
    /// 构造 <c>ScenePlaneEventScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketScenePlaneEventScNotify(List<ItemData> itemDatas) : base(CmdIds.ScenePlaneEventScNotify)
    {
        var itemList = new ItemList();
        foreach (var item in itemDatas) itemList.ItemList_.Add(item.ToProto());

        var data = new ScenePlaneEventScNotify
        {
            GetItemList = itemList
        };

        SetData(data);
    }

    /// <summary>
    /// 构造 <c>ScenePlaneEventScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketScenePlaneEventScNotify(ItemList list) : base(CmdIds.ScenePlaneEventScNotify)
    {
        var data = new ScenePlaneEventScNotify
        {
            GetItemList = list
        };

        SetData(data);
    }
}