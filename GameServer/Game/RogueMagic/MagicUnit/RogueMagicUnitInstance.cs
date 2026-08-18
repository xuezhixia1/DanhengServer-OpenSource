using EggLink.DanhengServer.Data.Excel;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.RogueMagic.MagicUnit;

public class RogueMagicUnitInstance(RogueMagicUnitExcel excel)
{
    public RogueMagicUnitExcel Excel { get; set; } = excel;
    public int UniqueId { get; set; }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public RogueMagicGameUnitInfo ToProto()
    {
        return new RogueMagicGameUnitInfo
        {
            UniqueId = (uint)UniqueId,
            GameMagicUnit = ToBasicInfo()
        };
    }

    /// <summary>
    /// 将当前对象转换为 <c>BasicInfo</c>。
    /// </summary>
    public RogueMagicGameUnit ToBasicInfo()
    {
        return new RogueMagicGameUnit
        {
            MagicUnitId = (uint)Excel.MagicUnitID,
            Level = (uint)Excel.MagicUnitLevel
        };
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
                GetMagicUnitList = ToProto()
            }
        };
    }

    /// <summary>
    /// 将当前对象转换为 <c>RemoveInfo</c>。
    /// </summary>
    public RogueCommonActionResult ToRemoveInfo(RogueCommonActionResultSourceType source)
    {
        return new RogueCommonActionResult
        {
            Source = source,
            RogueAction = new RogueCommonActionResultData
            {
                RemoveMagicUnitList = ToProto()
            }
        };
    }
}