namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MazePuzzleSwitchHand.json")]
public class MazePuzzleSwitchHandExcel : ExcelResource
{
    public int SwitchID { get; set; }
    public int PlaneID { get; set; }
    public int FloorID { get; set; }
    public List<int> SwitchHandID { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return SwitchID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MazePuzzleSwitchHandData.Add(SwitchID, this);
    }
}