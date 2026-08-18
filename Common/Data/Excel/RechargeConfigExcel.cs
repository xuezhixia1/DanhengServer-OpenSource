namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RechargeConfig.json")]
public class RechargeConfigExcel : ExcelResource
{
    public string TierID { get; set; } = "";
    public string ProductID { get; set; } = "";
    public int GiftType { get; set; }
    public int ListOrder { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return TierID.GetHashCode();
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RechargeConfigData[ProductID] = this;
    }
}