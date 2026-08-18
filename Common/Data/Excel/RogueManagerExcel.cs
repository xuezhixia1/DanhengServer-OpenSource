using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueManager.json")]
public class RogueManagerExcel : ExcelResource
{
    public int RogueSeason { get; set; }
    public string BeginTime { get; set; } = "";
    public string EndTime { get; set; } = "";
    public List<int> RogueAreaIDList { get; set; } = [];

    [JsonIgnore] public DateTime BeginTimeDate { get; set; }

    [JsonIgnore] public DateTime EndTimeDate { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return RogueSeason;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueManagerData.Add(GetId(), this);
        BeginTimeDate = DateTime.Parse(BeginTime);
        EndTimeDate = DateTime.Parse(EndTime);
    }
}