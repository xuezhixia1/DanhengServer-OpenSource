namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("TrainPartyAreaConfig.json")]
public class TrainPartyAreaConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public int RequireAreaID { get; set; }
    public int FirstStep { get; set; }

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
        GameData.TrainPartyAreaConfigData.Add(ID, this);
    }
}