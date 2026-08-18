using EggLink.DanhengServer.Proto;
using SqlSugar;

namespace EggLink.DanhengServer.Database.ChessRogue;

[SugarTable("ChessRogueNous")]
public class ChessRogueNousData : BaseDatabaseDataHelper
{
    [SugarColumn(IsJson = true)] public Dictionary<int, ChessRogueNousDiceData> RogueDiceData { get; set; } = [];
}

public class ChessRogueNousDiceData
{
    public int BranchId { get; set; }
    public Dictionary<int, int> Surfaces { get; set; } = [];
    public int AreaId { get; set; }
    public int DifficultyLevel { get; set; }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public ChessRogueDice ToProto()
    {
        return new ChessRogueDice
        {
            BranchId = (uint)BranchId,
            SurfaceList =
            {
                Surfaces.Select(x => new ChessRogueDiceSurfaceInfo
                    { DiceSlotId = (uint)x.Key, DiceSurfaceId = (uint)x.Value })
            }
            //MaxAreaId = (uint)AreaId,
            //MaxDifficultyLevel = (uint)DifficultyLevel
        };
    }
}