namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RechargeGiftConfig.json")]
public class RechargeGiftConfigExcel : ExcelResource
{
    public int GiftType { get; set; }
    public List<int> GiftIDList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return GiftType;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RechargeGiftConfigData.Add(GiftType, this);
    }
}