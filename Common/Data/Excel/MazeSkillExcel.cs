namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MazeSkill.json,MazeSkillLD.json", true)]
public class MazeSkillExcel : ExcelResource
{
    public int MazeSkillId { get; set; }
    public int MPCost { get; set; }
    public int MazeSkilltype { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MazeSkillId;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MazeSkillData.TryAdd(MazeSkillId, this);
    }
}