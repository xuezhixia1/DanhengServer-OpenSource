using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Custom;

public class BaseRogueBuffGroupExcel : ExcelResource
{
    public int GroupId { get; set; }
    [JsonIgnore] public List<BaseRogueBuffExcel> BuffList { get; set; } = [];
    [JsonIgnore] public bool IsLoaded { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return GroupId;
    }
}