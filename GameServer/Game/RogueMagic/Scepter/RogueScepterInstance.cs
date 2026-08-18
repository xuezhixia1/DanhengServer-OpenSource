using EggLink.DanhengServer.Data.Excel;
using EggLink.DanhengServer.GameServer.Game.RogueMagic.MagicUnit;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.RogueMagic.Scepter;

public class RogueScepterInstance(RogueMagicScepterExcel excel)
{
    public RogueMagicScepterExcel Excel { get; set; } = excel;
    public Dictionary<int, List<RogueMagicUnitInstance>> DressedUnits { get; set; } = [];

    /// <summary>
    /// 添加 <c>Unit</c>。
    /// </summary>
    public void AddUnit(int slot, RogueMagicUnitInstance unit)
    {
        DressedUnits.TryAdd(slot, []);

        DressedUnits[slot].Add(unit);
    }

    /// <summary>
    /// 移除 <c>Unit</c>。
    /// </summary>
    public void RemoveUnit(int slot)
    {
        DressedUnits.Remove(slot);
    }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public RogueMagicGameScepterInfo ToProto()
    {
        var proto = new RogueMagicGameScepterInfo
        {
            ModifierContent = ToBasicInfo()
        };

        foreach (var dressedUnit in DressedUnits)
        foreach (var unit in dressedUnit.Value)
            proto.ScepterDressInfo.Add(new RogueMagicScepterDressInfo
            {
                Slot = (uint)dressedUnit.Key,
                DressMagicUnitUniqueId = (uint)unit.UniqueId,
                Type = (uint)unit.Excel.MagicUnitType
            });

        foreach (var trench in Excel.TrenchCount) proto.TrenchCount.Add((uint)trench.Key, (uint)trench.Value);

        foreach (var unitInfo in Excel.LockMagicUnit)
            proto.LockedMagicUnitList.Add(new RogueMagicGameUnit
            {
                MagicUnitId = (uint)unitInfo.MagicUnitId,
                Level = (uint)unitInfo.MagicUnitLevel
            });

        return proto;
    }

    /// <summary>
    /// 将当前对象转换为 <c>GetInfo</c>。
    /// </summary>
    public RogueCommonActionResult ToGetInfo(RogueCommonActionResultSourceType source)
    {
        return new RogueCommonActionResult
        {
            Source = source,
            RogueAction = new RogueCommonActionResultData
            {
                GetScepterList = ToGetInfo()
            }
        };
    }

    /// <summary>
    /// 将当前对象转换为 <c>DressInfo</c>。
    /// </summary>
    public RogueCommonActionResult ToDressInfo(RogueCommonActionResultSourceType source)
    {
        return new RogueCommonActionResult
        {
            Source = source,
            RogueAction = new RogueCommonActionResultData
            {
                DressScepterList = ToDressInfo()
            }
        };
    }

    /// <summary>
    /// 将当前对象转换为 <c>BattleScepterInfo</c>。
    /// </summary>
    public BattleRogueMagicScepter ToBattleScepterInfo()
    {
        var proto = new BattleRogueMagicScepter
        {
            ScepterId = (uint)Excel.ScepterID,
            Level = (uint)Excel.ScepterLevel
        };

        foreach (var trench in Excel.TrenchCount) proto.TrenchCount.Add((uint)trench.Key, (uint)trench.Value);

        foreach (var unitInfo in Excel.LockMagicUnit)
            proto.RogueMagicUnitInfoList.Add(new BattleRogueMagicUnit
            {
                MagicUnitId = (uint)unitInfo.MagicUnitId,
                Level = (uint)unitInfo.MagicUnitLevel
            });

        foreach (var unitInfo in DressedUnits)
        foreach (var unit in unitInfo.Value)
            proto.RogueMagicUnitInfoList.Add(new BattleRogueMagicUnit
            {
                MagicUnitId = (uint)unit.Excel.MagicUnitID,
                Level = (uint)unit.Excel.MagicUnitLevel,
                DiceSlotId = (uint)unitInfo.Key
            });

        return proto;
    }

    /// <summary>
    /// 将当前对象转换为 <c>BasicInfo</c>。
    /// </summary>
    public RogueMagicScepter ToBasicInfo()
    {
        var proto = new RogueMagicScepter
        {
            ScepterId = (uint)Excel.ScepterID,
            Level = (uint)Excel.ScepterLevel
        };

        return proto;
    }

    /// <summary>
    /// 将当前对象转换为 <c>GetInfo</c>。
    /// </summary>
    public RogueCommonGetScepter ToGetInfo()
    {
        var proto = new RogueCommonGetScepter
        {
            UpdateScepterInfo = ToProto()
        };

        return proto;
    }

    /// <summary>
    /// 将当前对象转换为 <c>DressInfo</c>。
    /// </summary>
    public RogueCommonDressScepter ToDressInfo()
    {
        var proto = new RogueCommonDressScepter
        {
            UpdateScepterInfo = ToProto()
        };

        return proto;
    }
}