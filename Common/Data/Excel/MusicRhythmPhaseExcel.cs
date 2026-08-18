namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MusicRhythmPhase.json")]
public class MusicRhythmPhaseExcel : ExcelResource
{
    public int Phase { get; set; }
    public int SongID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return Phase;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MusicRhythmPhaseData.Add(Phase, this);
    }
}