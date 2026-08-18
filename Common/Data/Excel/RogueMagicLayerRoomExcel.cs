namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMagicLayerRoom.json")]
public class RogueMagicLayerRoomExcel : ExcelResource
{
    public int LayerID { get; set; }
    public int RoomIndex { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return LayerID * 100 + RoomIndex;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        if (!GameData.RogueMagicLayerIdRoomCountDict.TryAdd(LayerID, 1))
            GameData.RogueMagicLayerIdRoomCountDict[LayerID]++;
    }
}