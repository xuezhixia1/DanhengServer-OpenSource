using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.EraFlipper;

public class PacketChangeEraFlipperDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>ChangeEraFlipperDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChangeEraFlipperDataScRsp(ChangeEraFlipperDataCsReq req) : base(CmdIds.ChangeEraFlipperDataScRsp)
    {
        var proto = new ChangeEraFlipperDataScRsp
        {
            Data = req.Data
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>ChangeEraFlipperDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketChangeEraFlipperDataScRsp(Retcode code) : base(CmdIds.ChangeEraFlipperDataScRsp)
    {
        var proto = new ChangeEraFlipperDataScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }
}