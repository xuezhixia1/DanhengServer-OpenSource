namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightEquipUpgrade.json")]
public class GridFightEquipUpgradeExcel : ExcelResource
{
    public uint PreID { get; set; }
    public uint UpgradeID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)PreID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightEquipUpgradeData.TryAdd(PreID, this);
    }
}