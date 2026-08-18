namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueNousDiceBranch.json")]
public class RogueNousDiceBranchExcel : ExcelResource
{
    public int BranchID { get; set; }
    public int DefaultUltraSurface { get; set; }
    public List<int> DefaultCommonSurfaceList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return BranchID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueNousDiceBranchData[BranchID] = this;
    }

    /// <summary>
    /// 获取 <c>DefaultSurfaceList</c>。
    /// </summary>
    public List<int> GetDefaultSurfaceList()
    {
        var list = new List<int>
        {
            DefaultUltraSurface
        };
        list.AddRange(DefaultCommonSurfaceList);

        return list;
    }
}