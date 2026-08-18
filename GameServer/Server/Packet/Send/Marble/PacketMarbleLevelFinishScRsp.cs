using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Marble;

public class PacketMarbleLevelFinishScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>MarbleLevelFinishScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketMarbleLevelFinishScRsp(uint levelId) : base(CmdIds.MarbleLevelFinishScRsp)
    {
        var proto = new MarbleLevelFinishScRsp
        {
            MarbleLevelId = levelId
        };

        SetData(proto);
    }
}