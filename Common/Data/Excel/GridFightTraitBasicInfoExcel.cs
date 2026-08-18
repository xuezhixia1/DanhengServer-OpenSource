namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightTraitBasicInfo.json")]
public class GridFightTraitBasicInfoExcel : ExcelResource
{
    public uint ID { get; set; }
    public uint SeasonID { get; set; }
    public List<uint> TraitEffectList { get; set; } = [];
    public List<uint> BEIDList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)ID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightTraitBasicInfoData.TryAdd(ID, this);
    }
}