using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.TalkEvent;

public class PacketGetNpcTakenRewardScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetNpcTakenRewardScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetNpcTakenRewardScRsp(uint npcId) : base(CmdIds.GetNpcTakenRewardScRsp)
    {
        var proto = new GetNpcTakenRewardScRsp
        {
            NpcId = npcId
        };
        SetData(proto);
    }
}