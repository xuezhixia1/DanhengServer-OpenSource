using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Message;

public class PacketFinishSectionIdScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>FinishSectionIdScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketFinishSectionIdScRsp(uint sectionId) : base(CmdIds.FinishSectionIdScRsp)
    {
        var proto = new FinishSectionIdScRsp
        {
            SectionId = sectionId
        };

        SetData(proto);
    }
}