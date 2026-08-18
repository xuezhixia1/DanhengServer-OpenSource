using EggLink.DanhengServer.Data.Custom;
using EggLink.DanhengServer.GameServer.Game.RogueTourn;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.GameServer.Game.Rogue.Buff;

public class RogueBuffSelectMenu(BaseRogueInstance rogue)
{
    public int HintId { get; set; } = 1;
    public List<BaseRogueBuffExcel> Buffs { get; set; } = [];
    public int RollMaxCount { get; set; } = rogue.BaseRerollCount;
    public int RollCount { get; set; }
    public int RollFreeCount { get; set; } = rogue.BaseRerollFreeCount;
    public int RollCost { get; set; } = rogue.CurRerollCost;
    public int QueueAppend { get; set; } = 3;
    public bool IsAeonBuff { get; set; } = false;
    public int CurCount { get; set; } = 1;
    public int TotalCount { get; set; } = 1;
    public List<BaseRogueBuffExcel> BuffPool { get; set; } = [];

    /// <summary>
    /// 随机抽取 <c>Buff</c>。
    /// </summary>
    public void RollBuff(List<BaseRogueBuffExcel> buffs, int count = 3)
    {
        BuffPool.Clear();
        BuffPool.AddRange(buffs);

        var list = new RandomList<BaseRogueBuffExcel>();

        foreach (var buff in buffs)
            if (buff.RogueBuffType == rogue.RogueBuffType)
                list.Add(buff, 20);
            else
                list.Add(buff, 15);
        var result = new List<BaseRogueBuffExcel>();

        for (var i = 0; i < count; i++)
        {
            var buff = list.GetRandom();
            if (buff != null)
            {
                result.Add(buff);
                list.Remove(buff);
            }

            if (list.GetCount() == 0) break; // No more buffs to roll
        }

        Buffs = result;
    }

    /// <summary>
    /// 重新随机抽取 <c>Buff</c>。
    /// </summary>
    public async ValueTask RerollBuff()
    {
        if (RollFreeCount > 0)
        {
            RollFreeCount--; // Free reroll
        }
        else
        {
            if (RollMaxCount - RollCount <= 0) return;
            RollCount++; // Paid reroll
            await rogue.CostMoney(RollCost);
        }

        RollBuff(BuffPool.ToList());
    }

    /// <summary>
    /// 获取 <c>ActionInstance</c>。
    /// </summary>
    public RogueActionInstance GetActionInstance()
    {
        rogue.CurActionQueuePosition += QueueAppend;
        return new RogueActionInstance
        {
            QueuePosition = rogue.CurActionQueuePosition,
            RogueBuffSelectMenu = this
        };
    }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public RogueCommonBuffSelectInfo ToProto()
    {
        var info = new RogueCommonBuffSelectInfo
        {
            CanRoll = true,
            RollBuffCount = (uint)RollCount,
            RollBuffFreeCount = (uint)RollFreeCount,
            RollBuffMaxCount = (uint)RollMaxCount,
            SourceCurCount = (uint)CurCount,
            RollBuffCostData = new ItemCostData
            {
                ItemList =
                {
                    new ItemCost
                    {
                        PileItem = new PileItem
                        {
                            ItemId = 31,
                            ItemNum = (uint)RollCost
                        }
                    }
                }
            },
            SourceHintId = (uint)HintId,
            HandbookUnlockBuffIdList = { Buffs.Select(x => (uint)x.MazeBuffID) },
            SelectBuffs = { Buffs.Select(x => x.ToProto()) }
        };

        if (rogue is RogueTournInstance)
        {
            info.RollBuffCostData = null;
            info.HandbookUnlockBuffIdList.Clear();
        }

        return info;
    }

    /// <summary>
    /// 将当前对象转换为 <c>ReforgeProto</c>。
    /// </summary>
    public RogueCommonBuffReforgeSelectInfo ToReforgeProto()
    {
        return new RogueCommonBuffReforgeSelectInfo
        {
            SelectBuffs = { Buffs.Select(x => x.ToProto()) }
        };
    }
}