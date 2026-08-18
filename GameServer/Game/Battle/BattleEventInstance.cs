using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.Battle;

public class BattleEventInstance(int battleEventId, int curSp, int maxSp = 10000)
{
    public int BattleEventId { get; set; } = battleEventId;
    public int CurSp { get; set; } = curSp;
    public int MaxSp { get; set; } = maxSp;

    /// <summary>
    /// 添加 <c>Sp</c>。
    /// </summary>
    public void AddSp(int sp)
    {
        CurSp = Math.Min(CurSp + sp, MaxSp);
    }

    /// <summary>
    /// 扣除指定数量的技能点。
    /// </summary>
    public void SubSp(int sp)
    {
        CurSp = Math.Max(CurSp - sp, 0);
    }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public BattleEventBattleInfo ToProto()
    {
        return new BattleEventBattleInfo
        {
            BattleEventId = (uint)BattleEventId,
            Status = new BattleEventProperty
            {
                SpBar = new SpBarInfo
                {
                    CurSp = (uint)CurSp,
                    MaxSp = (uint)MaxSp
                }
            }
        };
    }
}