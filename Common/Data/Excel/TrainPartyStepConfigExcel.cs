namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("TrainPartyStepConfig.json")]
public class TrainPartyStepConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public int CoinCost { get; set; }
    public int GroupID { get; set; }
    public int SortID { get; set; }
    public List<int> StaticPropIDList { get; set; } = [];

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
        GameData.TrainPartyStepConfigData.Add(ID, this);
    }
}