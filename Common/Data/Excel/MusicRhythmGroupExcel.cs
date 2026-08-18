namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MusicRhythmGroup.json")]
public class MusicRhythmGroupExcel : ExcelResource
{
    public int ID { get; set; }
    public int Index { get; set; }
    public int Phase { get; set; }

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
        GameData.MusicRhythmGroupData.Add(ID, this);
    }
}