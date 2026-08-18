using EggLink.DanhengServer.GameServer.Game.Lobby;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Lobby;

public class PacketLobbyJoinScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>LobbyJoinScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketLobbyJoinScRsp(Retcode retcode) : base(CmdIds.LobbyJoinScRsp)
    {
        var proto = new LobbyJoinScRsp
        {
            Retcode = (uint)retcode
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>LobbyJoinScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketLobbyJoinScRsp(LobbyRoomInstance room) : base(CmdIds.LobbyJoinScRsp)
    {
        var proto = new LobbyJoinScRsp
        {
            RoomId = (ulong)room.RoomId,
            FightGameMode = room.GameMode,
            LobbyBasicInfo = { room.Players.Select(x => x.ToProto()) },
            LobbyMode = (uint)room.LobbyMode
        };

        SetData(proto);
    }
}