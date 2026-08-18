using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Mission;

public class PacketMissionAcceptScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>MissionAcceptScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketMissionAcceptScNotify(int missionId) : this([missionId])
    {
    }

    /// <summary>
    /// 构造 <c>MissionAcceptScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketMissionAcceptScNotify(List<int> missionIds) : base(CmdIds.MissionAcceptScNotify)
    {
        var proto = new MissionAcceptScNotify();
        foreach (var missionId in missionIds) proto.SubMissionIdList.Add((uint)missionId);

        SetData(proto);
    }
}