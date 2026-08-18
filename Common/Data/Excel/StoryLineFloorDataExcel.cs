namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("StoryLineFloorData.json")]
public class StoryLineFloorDataExcel : ExcelResource
{
    public int FloorID { get; set; }
    public int StoryLineID { get; set; }
    public int DimensionID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return FloorID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.StoryLineFloorDataData.TryGetValue(StoryLineID, out var data);
        if (data == null)
        {
            data = [];
            GameData.StoryLineFloorDataData.Add(StoryLineID, data);
        }

        data.Add(FloorID, this);
    }
}