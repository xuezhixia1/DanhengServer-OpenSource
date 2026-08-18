using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.EraFlipper;

public class PacketResetEraFlipperDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ResetEraFlipperDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketResetEraFlipperDataScRsp(int regionId, int state, bool leave) : base(CmdIds.ResetEraFlipperDataScRsp)
    {
        var proto = new ResetEraFlipperDataScRsp
        {
            Data = new EraFlipperDataList
            {
                EraFlipperDataList_ =
                {
                    new EraFlipperData
                    {
                        EraFlipperRegionId = (uint)regionId,
                        State = (uint)state
                    }
                }
            },
            PAHMAGPFDDJ = leave
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>ResetEraFlipperDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketResetEraFlipperDataScRsp(Retcode code) : base(CmdIds.ResetEraFlipperDataScRsp)
    {
        var proto = new ResetEraFlipperDataScRsp
        {
            Retcode = (uint)code
        };
        SetData(proto);
    }
}