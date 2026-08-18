namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournPermanentTalent.json")]
public class RogueTournPermanentTalentExcel : ExcelResource
{
    public int TalentID { get; set; }
    public List<int> NextTalentIDList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return TalentID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournPermanentTalentData.TryAdd(TalentID, this);
    }
}