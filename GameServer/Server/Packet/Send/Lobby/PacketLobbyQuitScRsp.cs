using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Lobby;

public class PacketLobbyQuitScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>LobbyQuitScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketLobbyQuitScRsp(Retcode code) : base(CmdIds.LobbyQuitScRsp)
    {
        var proto = new LobbyModifyPlayerInfoScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }
}