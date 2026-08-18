using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Offering;

public class PacketGetOfferingInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetOfferingInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetOfferingInfoScRsp(List<OfferingTypeData> dataList) : base(CmdIds.GetOfferingInfoScRsp)
    {
        var proto = new GetOfferingInfoScRsp
        {
            OfferingInfoList = { dataList.Select(data => data.ToProto()).ToList() }
        };

        SetData(proto);
    }
}