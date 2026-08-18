namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueRoom.json")]
public class RogueRoomExcel : ExcelResource
{
    public int RogueRoomID { get; set; }
    public int RogueRoomType { get; set; }
    public int MapEntrance { get; set; }
    public int GroupID { get; set; }
    public Dictionary<int, int> GroupWithContent { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return RogueRoomID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueRoomData.Add(RogueRoomID, this);
    }
}