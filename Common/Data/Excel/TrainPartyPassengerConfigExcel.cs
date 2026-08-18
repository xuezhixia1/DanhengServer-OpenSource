namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("TrainPartyPassengerConfig.json")]
public class TrainPartyPassengerConfigExcel : ExcelResource
{
    public int PassengerID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return PassengerID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.TrainPartyPassengerConfigData.Add(PassengerID, this);
    }
}