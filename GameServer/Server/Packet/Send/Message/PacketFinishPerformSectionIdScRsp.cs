using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Message;

public class PacketFinishPerformSectionIdScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>FinishPerformSectionIdScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketFinishPerformSectionIdScRsp(uint sectionId) : base(CmdIds.FinishPerformSectionIdScRsp)
    {
        var proto = new FinishPerformSectionIdScRsp
        {
            SectionId = sectionId
        };

        SetData(proto);
    }
}