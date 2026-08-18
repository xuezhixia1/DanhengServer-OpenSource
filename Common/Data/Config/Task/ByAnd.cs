using Newtonsoft.Json.Linq;

namespace EggLink.DanhengServer.Data.Config.Task;

public class ByAnd : PredicateConfigInfo
{
    public List<PredicateConfigInfo> PredicateList { get; set; } = [];

    /// <summary>
    /// 加载 <c>FromJsonObject</c> 数据。
    /// </summary>
    public new static PredicateConfigInfo LoadFromJsonObject(JObject obj)
    {
        var info = new ByAnd
        {
            Type = obj[nameof(Type)]!.ToObject<string>()!
        };

        foreach (var item in
                 obj[nameof(PredicateList)]?.Select(x => PredicateConfigInfo.LoadFromJsonObject((x as JObject)!)) ?? [])
            info.PredicateList.Add(item);

        return info;
    }
}