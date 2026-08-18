namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("EquipmentPromotionConfig.json")]
public class EquipmentPromotionConfigExcel : ExcelResource
{
    public int EquipmentID { get; set; }
    public int Promotion { get; set; }
    public int MaxLevel { get; set; }
    public int WorldLevelRequire { get; set; }
    public List<ItemParam> PromotionCostList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return EquipmentID * 10 + Promotion;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.EquipmentPromotionConfigData.Add(GetId(), this);
    }

    public class ItemParam
    {
        public int ItemID;
        public int ItemNum;
    }
}