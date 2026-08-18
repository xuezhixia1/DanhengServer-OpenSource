using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Activity;

public class PacketTrialActivityDataChangeScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>TrialActivityDataChangeScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketTrialActivityDataChangeScNotify(uint stageId) : base(CmdIds.TrialActivityDataChangeScNotify)
    {
        var proto = new TrialActivityDataChangeScNotify
        {
            TrialActivityInfo =
            {
                StageId = stageId
            }
        };

        SetData(proto);
    }
}