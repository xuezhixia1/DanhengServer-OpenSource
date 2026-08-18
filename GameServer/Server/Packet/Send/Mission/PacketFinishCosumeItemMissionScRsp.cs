using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Mission;

public class PacketFinishCosumeItemMissionScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>FinishCosumeItemMissionScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketFinishCosumeItemMissionScRsp(uint subMissionId) : base(CmdIds.FinishCosumeItemMissionScRsp)
    {
        var proto = new FinishCosumeItemMissionScRsp
        {
            SubMissionId = subMissionId
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>FinishCosumeItemMissionScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketFinishCosumeItemMissionScRsp() : base(CmdIds.FinishCosumeItemMissionScRsp)
    {
        var proto = new FinishCosumeItemMissionScRsp
        {
            Retcode = 1
        };
        SetData(proto);
    }
}