using EggLink.DanhengServer.Data.Config;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightTraitEffectLayerPa.json")]
public class GridFightTraitEffectLayerPaExcel : ExcelResource
{
    public uint ID { get; set; }
    public uint Layer { get; set; }
    public List<FixedValueInfo<double>> EffectParamList { get; set; } = [];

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
        GameData.GridFightTraitEffectLayerPaData.TryAdd(ID, []);
        GameData.GridFightTraitEffectLayerPaData[ID][Layer] = this;
    }
}