namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("AvatarPromotionConfig.json,AvatarPromotionConfigLD.json", true)]
public class AvatarPromotionConfigExcel : ExcelResource
{
    public int AvatarID { get; set; }
    public int Promotion { get; set; }
    public int MaxLevel { get; set; }
    public int PlayerLevelRequire { get; set; }
    public int WorldLevelRequire { get; set; }
    public List<ItemParam> PromotionCostList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return AvatarID * 10 + Promotion;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.AvatarPromotionConfigData.TryAdd(GetId(), this);
    }

    public class ItemParam
    {
        public int ItemID;
        public int ItemNum;
    }
}