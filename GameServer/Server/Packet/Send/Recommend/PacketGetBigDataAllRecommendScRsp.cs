using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Recommend;

public class PacketGetBigDataAllRecommendScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetBigDataAllRecommendScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetBigDataAllRecommendScRsp(BigDataRecommendType type) : base(CmdIds.GetBigDataAllRecommendScRsp)
    {
        var proto = new GetBigDataAllRecommendScRsp
        {
            BigDataRecommendType = type
        };

        SetData(proto);
    }
}