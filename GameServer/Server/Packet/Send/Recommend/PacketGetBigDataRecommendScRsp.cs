using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Recommend;

public class PacketGetBigDataRecommendScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetBigDataRecommendScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetBigDataRecommendScRsp(uint avatarId, BigDataRecommendType type)
        : base(CmdIds.GetBigDataRecommendScRsp)
    {
        var proto = new GetBigDataRecommendScRsp
        {
            HasRecommand = true,
            EquipAvatar = avatarId,
            BigDataRecommendType = type
        };

        SetData(proto);
    }
}