using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.TalkEvent;

public class PacketSelectInclinationTextScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SelectInclinationTextScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSelectInclinationTextScRsp(uint id) : base(CmdIds.SelectInclinationTextScRsp)
    {
        var proto = new SelectInclinationTextScRsp
        {
            TalkSentenceId = id
        };

        SetData(proto);
    }
}