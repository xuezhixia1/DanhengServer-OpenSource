namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightRoleStar.json")]
public class GridFightRoleStarExcel : ExcelResource
{
    public uint ID { get; set; }
    public uint Star { get; set; }
    public uint BEID { get; set; }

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
        GameData.GridFightRoleStarData.TryAdd(ID << 4 | Star, this);
    }
}