using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketGetPlayerDetailInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetPlayerDetailInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetPlayerDetailInfoScRsp(PlayerDetailInfo info) : base(CmdIds.GetPlayerDetailInfoScRsp)
    {
        var proto = new GetPlayerDetailInfoScRsp
        {
            DetailInfo = info
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>GetPlayerDetailInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetPlayerDetailInfoScRsp() : base(CmdIds.GetPlayerDetailInfoScRsp)
    {
        var proto = new GetPlayerDetailInfoScRsp
        {
            Retcode = 3612
        };

        SetData(proto);
    }
}