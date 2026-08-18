namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("BattleTargetConfig.json")]
public class BattleTargetConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public int TargetParam { get; set; }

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
        GameData.BattleTargetConfigData.TryAdd(ID, this);
    }
}