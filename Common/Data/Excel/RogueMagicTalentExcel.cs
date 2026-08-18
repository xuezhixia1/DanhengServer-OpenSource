namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMagicTalent.json")]
public class RogueMagicTalentExcel : ExcelResource
{
    public int TalentID { get; set; }
    public int Level { get; set; }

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
        GameData.RogueMagicTalentData.Add(TalentID, this);
    }
}