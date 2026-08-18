namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RelicExpType.json")]
public class RelicExpTypeExcel : ExcelResource
{
    public int TypeID { get; set; }
    public int Level { get; set; }
    public int Exp { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return TypeID * 100 + Level;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RelicExpTypeData.Add(GetId(), this);
    }
}