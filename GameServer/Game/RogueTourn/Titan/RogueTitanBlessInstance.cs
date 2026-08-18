using EggLink.DanhengServer.Data.Excel;
using EggLink.DanhengServer.GameServer.Game.Battle;

namespace EggLink.DanhengServer.GameServer.Game.RogueTourn.Titan;

public class RogueTitanBlessInstance
{
    public List<RogueTournTitanBlessExcel> BlessTypeExcel { get; } = [];

    public List<RogueTournTitanBlessExcel> EnhanceBlessList { get; } = [];

    /// <summary>
    /// 处理 <c>BattleStart</c> 事件。
    /// </summary>
    public void OnBattleStart(BattleInstance inst)
    {
        foreach (var bless in BlessTypeExcel)
            inst.Buffs.Add(new MazeBuff(bless.MazeBuffID, 1, -1)
            {
                WaveFlag = -1
            });

        foreach (var bless in EnhanceBlessList)
            inst.Buffs.Add(new MazeBuff(bless.MazeBuffID, 1, -1)
            {
                WaveFlag = -1
            });
    }
}