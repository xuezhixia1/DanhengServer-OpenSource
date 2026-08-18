using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.EraFlipper;

public class PacketEnterEraFlipperRegionScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>EnterEraFlipperRegionScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketEnterEraFlipperRegionScRsp(uint regionId) : base(CmdIds.EnterEraFlipperRegionScRsp)
    {
        var proto = new EnterEraFlipperRegionScRsp
        {
            EraFlipperRegionId = regionId
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>EnterEraFlipperRegionScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketEnterEraFlipperRegionScRsp(Retcode code) : base(CmdIds.EnterEraFlipperRegionScRsp)
    {
        var proto = new EnterEraFlipperRegionScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }
}