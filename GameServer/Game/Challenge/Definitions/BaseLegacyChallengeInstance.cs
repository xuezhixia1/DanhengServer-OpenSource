using EggLink.DanhengServer.Data.Excel;
using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Proto.ServerSide;
using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.GameServer.Game.Challenge.Definitions;

public abstract class BaseLegacyChallengeInstance(PlayerInstance player, ChallengeDataPb data)
    : BaseChallengeInstance(player, data)
{
    public bool IsWin { get; set; }
    public abstract ChallengeConfigExcel Config { get; }
    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public abstract CurChallenge ToProto();

    /// <summary>
    /// 获取 <c>Stars</c>。
    /// </summary>
    public abstract uint GetStars();
    /// <summary>
    /// 获取 <c>CurrentExtraLineupType</c>。
    /// </summary>
    public abstract int GetCurrentExtraLineupType();
    /// <summary>
    /// 设置 <c>StartPos</c>。
    /// </summary>
    public abstract void SetStartPos(Position pos);
    /// <summary>
    /// 设置 <c>StartRot</c>。
    /// </summary>
    public abstract void SetStartRot(Position rot);
    /// <summary>
    /// 设置 <c>SavedMp</c>。
    /// </summary>
    public abstract void SetSavedMp(int mp);

    /// <summary>
    /// 获取 <c>Score1</c>。
    /// </summary>
    public virtual uint GetScore1()
    {
        return 0;
    }

    /// <summary>
    /// 获取 <c>Score2</c>。
    /// </summary>
    public virtual uint GetScore2()
    {
        return 0;
    }

    /// <summary>
    /// 将当前对象转换为 <c>StageInfo</c>。
    /// </summary>
    public virtual ChallengeStageInfo ToStageInfo()
    {
        return new ChallengeStageInfo();
    }
}