namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("AvatarExpItemConfig.json")]
public class AvatarExpItemConfigExcel : ExcelResource
{
    public int ItemID { get; set; }
    public int Exp { get; set; }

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
        if (Exp > 0) GameData.AvatarExpItemConfigData.Add(GetId(), this);
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        GameData.ItemConfigData.TryGetValue(ItemID, out var itemConfig);
        if (itemConfig == null) return;
        itemConfig.Exp = Exp;
    }
}