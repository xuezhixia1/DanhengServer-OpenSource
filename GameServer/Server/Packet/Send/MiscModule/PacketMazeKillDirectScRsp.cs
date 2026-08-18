using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.MiscModule;

public class PacketMazeKillDirectScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>MazeKillDirectScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketMazeKillDirectScRsp(List<uint> entityIds) : base(CmdIds.MazeKillDirectScRsp)
    {
        var proto = new MazeKillDirectScRsp
        {
            EntityList = { entityIds }
        };

        SetData(proto);
    }
}