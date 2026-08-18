namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("StroyLineTrialAvatarData.json")]
public class StroyLineTrialAvatarDataExcel : ExcelResource
{
    public int StoryLineID { get; set; }
    public List<int> TrialAvatarList { get; set; } = [];
    public List<int> InitTrialAvatarList { get; set; } = [];
    public int CaptainAvatarID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return StoryLineID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.StroyLineTrialAvatarDataData[StoryLineID] = this;
    }
}