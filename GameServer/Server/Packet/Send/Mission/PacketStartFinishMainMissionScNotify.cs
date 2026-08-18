using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Mission;

public class PacketStartFinishMainMissionScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>StartFinishMainMissionScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketStartFinishMainMissionScNotify(int missionId) : base(CmdIds.StartFinishMainMissionScNotify)
    {
        var proto = new StartFinishMainMissionScNotify
        {
            MainMissionId = (uint)missionId
        };

        SetData(proto);
    }
}