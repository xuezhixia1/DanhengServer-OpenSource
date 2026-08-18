using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Recommend;

public class PacketRelicSmartWearGetPinRelicScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RelicSmartWearGetPinRelicScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRelicSmartWearGetPinRelicScRsp(uint avatarId) : base(CmdIds.RelicSmartWearGetPinRelicScRsp)
    {
        var proto = new RelicSmartWearGetPinRelicScRsp
        {
            AvatarId = avatarId
        };

        SetData(proto);
    }
}