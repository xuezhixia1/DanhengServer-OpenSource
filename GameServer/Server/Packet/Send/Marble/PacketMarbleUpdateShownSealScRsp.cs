using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Marble;

public class PacketMarbleUpdateShownSealScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>MarbleUpdateShownSealScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketMarbleUpdateShownSealScRsp(ICollection<uint> sealList) : base(CmdIds.MarbleUpdateShownSealScRsp)
    {
        var proto = new MarbleUpdateShownSealScRsp
        {
            UpdateSealList = { sealList }
        };

        SetData(proto);
    }
}