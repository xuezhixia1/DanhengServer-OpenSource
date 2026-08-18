namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MarbleSeal.json")]
public class MarbleSealExcel : ExcelResource
{
    public int ID { get; set; }
    public int Attack { get; set; }
    public float MaxSpeed { get; set; }
    public float Mass { get; set; }
    public int Hp { get; set; }
    public int ActionPriority { get; set; }
    public float Size { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MarbleSealData.Add(ID, this);
    }
}