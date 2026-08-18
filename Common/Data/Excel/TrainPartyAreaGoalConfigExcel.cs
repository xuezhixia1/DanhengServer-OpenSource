namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("TrainPartyAreaGoalConfig.json")]
public class TrainPartyAreaGoalConfigExcel : ExcelResource
{
    public int AreaID { get; set; }
    public int ID { get; set; }
    public List<int> StepGroupList { get; set; } = [];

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
        GameData.TrainPartyAreaGoalConfigData.Add(ID, this);
    }
}