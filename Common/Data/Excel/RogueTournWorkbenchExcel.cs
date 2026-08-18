using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournWorkbench.json")]
public class RogueTournWorkbenchExcel : ExcelResource
{
    public int WorkbenchID { get; set; }
    public List<int> FuncList { get; set; } = [];

    [JsonIgnore] public List<RogueTournWorkbenchFuncExcel> Funcs { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return WorkbenchID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournWorkbenchData.Add(WorkbenchID, this);
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        foreach (var func in FuncList)
            if (GameData.RogueTournWorkbenchFuncData.TryGetValue(func, out var funcExcel))
                Funcs.Add(funcExcel);
    }
}