using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Activity;

public class PacketCurTrialActivityScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>CurTrialActivityScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketCurTrialActivityScNotify(uint stageId, TrialActivityStatus status) : base(
        CmdIds.CurTrialActivityScNotify)
    {
        var proto = new CurTrialActivityScNotify
        {
            ActivityStageId = stageId,
            Status = status
        };

        SetData(proto);
    }
}