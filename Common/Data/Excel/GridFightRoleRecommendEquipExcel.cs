namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightRoleRecommendEquip.json")]
public class GridFightRoleRecommendEquipExcel : ExcelResource
{
    public uint RoleID { get; set; }
    public List<uint> FirstRecommendEquipList { get; set; } = [];
    public List<uint> SecondRecommendEquipList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)RoleID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightRoleRecommendEquipData.TryAdd(RoleID, this);
    }
}