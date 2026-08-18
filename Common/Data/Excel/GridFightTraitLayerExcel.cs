namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightTraitLayer.json")]
public class GridFightTraitLayerExcel : ExcelResource
{
    public uint TraitID { get; set; }
    public uint Layer { get; set; }
    public uint MazebuffID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)TraitID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightTraitLayerData.TryAdd(TraitID, []);
        GameData.GridFightTraitLayerData[TraitID].TryAdd(Layer, this);
    }
}