namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("DecideAvatarOrder.json")]
public class DecideAvatarOrderExcel : ExcelResource
{
    public int ItemID { get; set; } = 0;
    public int Order { get; set; } = 0;

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ItemID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.DecideAvatarOrderData.Add(ItemID, this);
    }
}