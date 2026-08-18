namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("PetConfig.json")]
public class PetExcel : ExcelResource
{
    public int PetID { get; set; }
    public int PetItemID { get; set; }
    public int SummonUnitID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return PetID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.PetData.Add(PetID, this);
    }
}