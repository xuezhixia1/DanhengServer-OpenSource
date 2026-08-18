namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RollShopReward.json")]
public class RollShopRewardExcel : ExcelResource
{
    public uint GroupID { get; set; }
    public uint RewardID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)RewardID;
    }


    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RollShopRewardData.Add(GetId(), this);
    }
}