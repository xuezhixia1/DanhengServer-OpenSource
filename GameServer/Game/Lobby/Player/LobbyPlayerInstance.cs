using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.Lobby.Player;

public class LobbyPlayerInstance(PlayerInstance player, LobbyCharacterType characterType, LobbyRoomInstance lobby)
{
    public PlayerInstance Player { get; } = player;
    public List<int> EquippedSealList { get; set; } = [];
    public LobbyCharacterType CharacterType { get; set; } = characterType;
    public LobbyCharacterStatus CharacterStatus { get; set; } = LobbyCharacterStatus.Idle;
    public LobbyRoomInstance LobbyRoom { get; set; } = lobby;

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public LobbyBasicInfo ToProto()
    {
        return new LobbyBasicInfo
        {
            PlayerLobbyInfo = new LobbyPlayerInfo
            {
                CharacterType = CharacterType,
                Status = CharacterStatus
            },
            StageInfo = new LobbyGameInfo
            {
                LobbyMarbleInfo = new LobbyMarbleInfo
                {
                    LobbySealList = { EquippedSealList.Select(x => (uint)x) },
                    Rank = 1
                }
            },
            BasicInfo = Player.Data.ToLobbyProto()
        };
    }
}