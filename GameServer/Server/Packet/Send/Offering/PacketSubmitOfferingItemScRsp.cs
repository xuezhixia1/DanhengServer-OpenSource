using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Offering;

public class PacketSubmitOfferingItemScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SubmitOfferingItemScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSubmitOfferingItemScRsp(Retcode ret, OfferingTypeData? data) : base(CmdIds.SubmitOfferingItemScRsp)
    {
        var proto = new SubmitOfferingItemScRsp
        {
            Retcode = (uint)ret
        };

        if (data != null) proto.OfferingInfo = data.ToProto();

        SetData(proto);
    }
}