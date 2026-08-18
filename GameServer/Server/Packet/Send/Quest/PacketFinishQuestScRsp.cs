using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Quest;

public class PacketFinishQuestScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>FinishQuestScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketFinishQuestScRsp(Retcode retCode) : base(CmdIds.FinishQuestScRsp)
    {
        var proto = new FinishQuestScRsp
        {
            Retcode = (uint)retCode
        };

        SetData(proto);
    }
}