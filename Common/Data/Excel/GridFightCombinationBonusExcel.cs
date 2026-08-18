namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightCombinationBonus.json")]
public class GridFightCombinationBonusExcel : ExcelResource
{
    public uint BonusID { get; set; }
    public List<uint> CombinationBonusList { get; set; } = [];
    public List<uint> BonusNumberList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)BonusID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightCombinationBonusData.TryAdd(BonusID, this);
    }
}