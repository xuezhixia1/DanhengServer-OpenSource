namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournLayerRoom.json")]
public class RogueTournLayerRoomExcel : ExcelResource
{
    public int LayerID { get; set; }
    public int RoomIndex { get; set; }
    public Dictionary<int, int> Door1 { get; set; } = [];
    public Dictionary<int, int> Door2 { get; set; } = [];
    public Dictionary<int, int> Door3 { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return LayerID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournLayerRoomData.TryAdd(LayerID, []);
        GameData.RogueTournLayerRoomData[LayerID][RoomIndex] = this;
    }
}