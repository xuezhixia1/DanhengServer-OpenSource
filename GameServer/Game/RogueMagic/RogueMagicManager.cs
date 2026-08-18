using EggLink.DanhengServer.Data;
using EggLink.DanhengServer.Enums.RogueMagic;
using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.GameServer.Server.Packet.Send.Lineup;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.RogueMagic;

public class RogueMagicManager(PlayerInstance player) : BasePlayerManager(player)
{
    public RogueMagicInstance? RogueMagicInstance { get; set; }


    /// <summary>
    /// 启动 <c>RogueMagic</c>。
    /// </summary>
    public async ValueTask<(Retcode, RogueMagicInstance?)> StartRogueMagic(List<int> avatars, int area, int styleType,
        List<int> difficulty)
    {
        RogueMagicInstance = null;
        var areaExcel = GameData.RogueMagicAreaData.GetValueOrDefault(area);

        if (areaExcel == null)
            return (Retcode.RetRogueAreaInvalid, null);

        var baseAvatarIds = new List<int>();
        foreach (var avatar in avatars.Select(id => Player.AvatarManager!.GetFormalAvatar(id)))
        {
            if (avatar == null)
                return (Retcode.RetAvatarNotExist, null);

            avatar.SetCurHp(10000, true);
            avatar.SetCurSp(5000, true);
            baseAvatarIds.Add(avatar.BaseAvatarId);
        }

        Player.LineupManager!.SetExtraLineup(ExtraLineupType.LineupMagicRogue, baseAvatarIds);
        await Player.LineupManager!.GainMp(8, false);
        await Player.SendPacket(new PacketSyncLineupNotify(Player.LineupManager!.GetCurLineup()!));

        var instance = new RogueMagicInstance(Player, area, difficulty, styleType);
        RogueMagicInstance = instance;
        await instance.EnterRoom(1, RogueMagicRoomTypeEnum.Battle);
        return (Retcode.RetSucc, instance);
    }

    #region Serialization

    /// <summary>
    /// 将当前对象转换为 <c>GetInfo</c>。
    /// </summary>
    public RogueMagicGetInfo ToGetInfo()
    {
        var proto = new RogueMagicGetInfo
        {
            StoryInfo = ToStoryInfo(),
            RogueMagicTalentInfo = ToTalentInfo()
        };

        proto.RogueTournAreaInfo.AddRange(ToAreaInfoList());
        proto.RogueTournDifficultyInfo.AddRange(ToDifficultyInfoList());

        return proto;
    }

    /// <summary>
    /// 将当前对象转换为 <c>StoryInfo</c>。
    /// </summary>
    public RogueMagicStoryInfo ToStoryInfo()
    {
        var proto = new RogueMagicStoryInfo
        {
            FinishedMagicStoryList = { GameData.RogueMagicStoryData.Keys.Select(x => (uint)x) }
        };

        return proto;
    }

    /// <summary>
    /// 将当前对象转换为 <c>TalentInfo</c>。
    /// </summary>
    public RogueMagicTalentInfo ToTalentInfo()
    {
        var proto = new RogueMagicTalentInfo
        {
            TalentInfoList = new RogueTalentInfoList
            {
                TalentInfo =
                {
                    GameData.RogueMagicTalentData.Keys.Select(x => new RogueTalentInfo
                    {
                        TalentId = (uint)x,
                        Status = RogueTalentStatus.Enable
                    })
                }
            }
        };

        return proto;
    }

    /// <summary>
    /// 将当前对象转换为 <c>AreaInfoList</c>。
    /// </summary>
    public List<RogueMagicAreaInfo> ToAreaInfoList()
    {
        return (from area in GameData.RogueMagicAreaData.Values
            select new RogueMagicAreaInfo
                { AreaId = (uint)area.AreaID, Completed = true, IsUnlocked = true, IsTakenReward = true }).ToList();
    }

    /// <summary>
    /// 将当前对象转换为 <c>DifficultyInfoList</c>。
    /// </summary>
    public List<RogueMagicDifficultyInfo> ToDifficultyInfoList()
    {
        return (from difficulty in GameData.RogueMagicDifficultyCompData.Values
            select new RogueMagicDifficultyInfo
                { DifficultyId = (uint)difficulty.DifficultyCompID, IsUnlocked = true }).ToList();
    }

    #endregion
}