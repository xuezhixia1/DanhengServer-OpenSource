using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.Lobby;

/// <summary>
///     Server Manager:
///     a manager would be only initialized when the server is started
/// </summary>
public class LobbyServerManager
{
    public long CurLobbyRoomId { get; set; }
    public Dictionary<long, LobbyRoomInstance> LobbyRoomInstances { get; set; } = [];

    /// <summary>
    /// 创建 <c>LobbyRoom</c>。
    /// </summary>
    public async ValueTask<LobbyRoomInstance> CreateLobbyRoom(PlayerInstance ownerPlayer, int lobbyMode,
        List<int> sealList)
    {
        var roomId = ++CurLobbyRoomId;
        var room = new LobbyRoomInstance(ownerPlayer, roomId, FightGameMode.Marble, lobbyMode);
        LobbyRoomInstances.Add(roomId, room);
        await room.AddPlayer(ownerPlayer, sealList, LobbyCharacterType.LobbyCharacterLeader);

        return room;
    }

    /// <summary>
    /// 移除 <c>LobbyRoom</c>。
    /// </summary>
    public void RemoveLobbyRoom(long roomId)
    {
        LobbyRoomInstances.Remove(roomId, out _);
    }

    /// <summary>
    /// 获取 <c>PlayerJoinedRoom</c>。
    /// </summary>
    public LobbyRoomInstance? GetPlayerJoinedRoom(int uid)
    {
        foreach (var room in LobbyRoomInstances.Values)
            if (room.Players.Any(x => x.Player.Uid == uid))
                return room;

        return null;
    }
}