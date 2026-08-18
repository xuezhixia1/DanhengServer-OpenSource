namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueNousAeon.json")]
public class RogueNousAeonExcel : ExcelResource
{
    public int AeonID { get; set; }
    public int RogueBuffType { get; set; }
    public List<int> EffectParam1 { get; set; } = [];

    public int BattleEventBuffGroup { get; set; }
    public int BattleEventEnhanceBuffGroup { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return AeonID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueNousAeonData[AeonID] = this;
    }
}