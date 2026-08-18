namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightNodeTemplate.json")]
public class GridFightNodeTemplateExcel : ExcelResource
{
    public uint NodeTemplateID { get; set; }
    public uint PenaltyBonusRuleID { get; set; }
    public uint IsAugment { get; set; }
    public uint BasicGoldRewardNum { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)NodeTemplateID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightNodeTemplateData.TryAdd(NodeTemplateID, this);
    }
}