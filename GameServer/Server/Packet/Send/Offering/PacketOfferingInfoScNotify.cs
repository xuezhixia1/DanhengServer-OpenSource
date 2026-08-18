using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Offering;

public class PacketOfferingInfoScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>OfferingInfoScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketOfferingInfoScNotify(OfferingTypeData data) : base(CmdIds.OfferingInfoScNotify)
    {
        var proto = new OfferingInfoScNotify
        {
            OfferingInfo = data.ToProto()
        };

        SetData(proto);
    }
}