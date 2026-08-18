using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.MapRotation;

public class PacketInteractChargerScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>InteractChargerScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketInteractChargerScRsp(ChargerInfo chargerInfo) : base(CmdIds.InteractChargerScRsp)
    {
        var proto = new InteractChargerScRsp
        {
            ChargerInfo = chargerInfo
        };

        SetData(proto);
    }
}