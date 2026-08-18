namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ActionPointOverdraw.json")]
public class ActionPointOverdrawExcel : ExcelResource
{
    public int ActionPoint { get; set; }
    public int MazeBuff { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ActionPoint;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.ActionPointOverdrawData.Add(ActionPoint, this);
    }
}