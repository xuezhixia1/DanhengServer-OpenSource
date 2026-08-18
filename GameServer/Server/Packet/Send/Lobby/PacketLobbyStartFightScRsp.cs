using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Lobby;

public class PacketLobbyStartFightScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>LobbyStartFightScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketLobbyStartFightScRsp(Retcode code) : base(CmdIds.LobbyStartFightScRsp)
    {
        var proto = new LobbyStartFightScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }
}