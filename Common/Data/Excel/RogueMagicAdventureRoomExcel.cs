using EggLink.DanhengServer.Enums.Rogue;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueMagicAdventureRoom.json")]
public class RogueMagicAdventureRoomExcel : ExcelResource
{
    public int ParamGroupID { get; set; }
    public int RoomID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public RogueAdventureGameplayTypeEnum AdventureType { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return RoomID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueMagicAdventureRoomData.Add(RoomID, this);
    }
}