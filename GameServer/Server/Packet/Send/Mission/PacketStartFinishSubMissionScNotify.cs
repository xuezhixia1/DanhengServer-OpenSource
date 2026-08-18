using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Mission;

public class PacketStartFinishSubMissionScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>StartFinishSubMissionScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketStartFinishSubMissionScNotify(int missionId) : base(CmdIds.StartFinishSubMissionScNotify)
    {
        var proto = new StartFinishSubMissionScNotify
        {
            SubMissionId = (uint)missionId
        };

        SetData(proto);
    }
}