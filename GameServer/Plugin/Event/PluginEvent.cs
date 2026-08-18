using EggLink.DanhengServer.Command;
using EggLink.DanhengServer.GameServer.Game.Battle;
using EggLink.DanhengServer.GameServer.Game.Challenge.Definitions;
using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.GameServer.Game.Scene;
using EggLink.DanhengServer.GameServer.Game.Scene.Entity;
using EggLink.DanhengServer.Proto;
using LineupInfo = EggLink.DanhengServer.Database.Lineup.LineupInfo;

namespace EggLink.DanhengServer.GameServer.Plugin.Event;

public static class PluginEvent
{
    /// <summary>
    /// 调用 <c>OnPlayerHeartBeat</c>。
    /// </summary>
    public static void InvokeOnPlayerHeartBeat(PlayerInstance player)
    {
        OnPlayerHeartBeat?.Invoke(player);
    }

    /// <summary>
    /// 调用 <c>OnPlayerLogin</c>。
    /// </summary>
    public static void InvokeOnPlayerLogin(PlayerInstance player)
    {
        OnPlayerLogin?.Invoke(player);
    }

    /// <summary>
    /// 调用 <c>OnPlayerLogout</c>。
    /// </summary>
    public static void InvokeOnPlayerLogout(PlayerInstance player)
    {
        OnPlayerLogout?.Invoke(player);
    }

    /// <summary>
    /// 调用 <c>OnPlayerFinishSubMission</c>。
    /// </summary>
    public static void InvokeOnPlayerFinishSubMission(PlayerInstance player, int missionId)
    {
        OnPlayerFinishSubMission?.Invoke(player, missionId);
    }

    /// <summary>
    /// 调用 <c>OnPlayerFinishMainMission</c>。
    /// </summary>
    public static void InvokeOnPlayerFinishMainMission(PlayerInstance player, int missionId)
    {
        OnPlayerFinishMainMission?.Invoke(player, missionId);
    }

    /// <summary>
    /// 调用 <c>OnPlayerInteract</c>。
    /// </summary>
    public static void InvokeOnPlayerInteract(PlayerInstance player, EntityProp prop)
    {
        OnPlayerInteract?.Invoke(player, prop);
    }

    /// <summary>
    /// 调用 <c>OnPlayerLoadScene</c>。
    /// </summary>
    public static void InvokeOnPlayerLoadScene(PlayerInstance player, SceneInstance scene)
    {
        OnPlayerLoadScene?.Invoke(player, scene);
    }

    /// <summary>
    /// 调用 <c>OnPlayerEnterBattle</c>。
    /// </summary>
    public static void InvokeOnPlayerEnterBattle(PlayerInstance player, BattleInstance battle)
    {
        OnPlayerEnterBattle?.Invoke(player, battle);
    }

    /// <summary>
    /// 调用 <c>OnPlayerQuitBattle</c>。
    /// </summary>
    public static void InvokeOnPlayerQuitBattle(PlayerInstance player, PVEBattleResultCsReq result)
    {
        OnPlayerQuitBattle?.Invoke(player, result);
    }

    /// <summary>
    /// 调用 <c>OnPlayerEnterChallenge</c>。
    /// </summary>
    public static void InvokeOnPlayerEnterChallenge(PlayerInstance player, BaseChallengeInstance challenge)
    {
        OnPlayerEnterChallenge?.Invoke(player, challenge);
    }

    /// <summary>
    /// 调用 <c>OnPlayerQuitChallenge</c>。
    /// </summary>
    public static void InvokeOnPlayerQuitChallenge(PlayerInstance player, BaseChallengeInstance? challenge)
    {
        OnPlayerQuitChallenge?.Invoke(player, challenge);
    }

    /// <summary>
    /// 调用 <c>OnPlayerSyncLineup</c>。
    /// </summary>
    public static void InvokeOnPlayerSyncLineup(PlayerInstance player, LineupInfo? lineup)
    {
        OnPlayerSyncLineup?.Invoke(player, lineup);
    }

    /// <summary>
    /// 调用 <c>OnPlayerUseCommand</c>。
    /// </summary>
    public static void InvokeOnPlayerUseCommand(ICommandSender sender, string command)
    {
        OnPlayerUseCommand?.Invoke(sender, command);
    }

    #region Player

    public delegate void OnPlayerHeartBeatHandler(PlayerInstance player);

    public delegate void OnPlayerLoginHandler(PlayerInstance player);

    public delegate void OnPlayerLogoutHandler(PlayerInstance player);

    public delegate void OnPlayerFinishSubMissionHandler(PlayerInstance player, int missionId);

    public delegate void OnPlayerFinishMainMissionHandler(PlayerInstance player, int missionId);

    public delegate void OnPlayerInteractHandler(PlayerInstance player, EntityProp prop);

    public delegate void OnPlayerLoadSceneHandler(PlayerInstance player, SceneInstance scene);

    public delegate void OnPlayerEnterBattleHandler(PlayerInstance player, BattleInstance battle);

    public delegate void OnPlayerQuitBattleHandler(PlayerInstance player, PVEBattleResultCsReq result);

    public delegate void OnPlayerEnterChallengeHandler(PlayerInstance player, BaseChallengeInstance challenge);

    public delegate void OnPlayerQuitChallengeHandler(PlayerInstance player, BaseChallengeInstance? challenge);

    public delegate void OnPlayerSyncLineupHandler(PlayerInstance player, LineupInfo? lineup);

    public delegate void OnPlayerUseCommandHandler(ICommandSender sender, string command);

    #endregion

    #region Event

    public static event OnPlayerHeartBeatHandler? OnPlayerHeartBeat;
    public static event OnPlayerLoginHandler? OnPlayerLogin;
    public static event OnPlayerLogoutHandler? OnPlayerLogout;
    public static event OnPlayerFinishSubMissionHandler? OnPlayerFinishSubMission;
    public static event OnPlayerFinishMainMissionHandler? OnPlayerFinishMainMission;
    public static event OnPlayerInteractHandler? OnPlayerInteract;
    public static event OnPlayerLoadSceneHandler? OnPlayerLoadScene;
    public static event OnPlayerEnterBattleHandler? OnPlayerEnterBattle;
    public static event OnPlayerEnterChallengeHandler? OnPlayerEnterChallenge;
    public static event OnPlayerQuitBattleHandler? OnPlayerQuitBattle;
    public static event OnPlayerQuitChallengeHandler? OnPlayerQuitChallenge;
    public static event OnPlayerSyncLineupHandler? OnPlayerSyncLineup;
    public static event OnPlayerUseCommandHandler? OnPlayerUseCommand;

    #endregion
}