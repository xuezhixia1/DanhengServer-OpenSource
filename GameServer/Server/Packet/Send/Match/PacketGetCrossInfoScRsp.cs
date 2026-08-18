using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Match;

public class PacketGetCrossInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetCrossInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetCrossInfoScRsp() : base(CmdIds.GetCrossInfoScRsp)
    {
        var proto = new GetCrossInfoScRsp
        {
            FightGameMode = FightGameMode.Marble
        };

        SetData(proto);
    }
}