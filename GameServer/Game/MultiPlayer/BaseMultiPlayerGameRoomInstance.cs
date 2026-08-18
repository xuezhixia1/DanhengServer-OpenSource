using EggLink.DanhengServer.GameServer.Game.Lobby;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.MultiPlayer;

public abstract class BaseMultiPlayerGameRoomInstance(long roomId, LobbyRoomInstance parentLobby)
{
    public FightGameMode GameMode { get; } = parentLobby.GameMode;
    public long RoomId { get; } = roomId;
    public LobbyRoomInstance ParentLobby { get; } = parentLobby;
    public List<BaseGamePlayerInstance> Players { get; } = [];

    /// <summary>
    /// 获取 <c>PlayerById</c>。
    /// </summary>
    public BaseGamePlayerInstance? GetPlayerById(int uid)
    {
        return Players.FirstOrDefault(player => player.LobbyPlayer.Player.Uid == uid);
    }

    /// <summary>
    /// 将当前对象转换为 <c>SessionInfo</c>。
    /// </summary>
    public FightSessionInfo ToSessionInfo()
    {
        return new FightSessionInfo
        {
            SessionGameMode = GameMode,
            SessionRoomId = (ulong)RoomId
        };
    }
}