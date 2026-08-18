using EggLink.DanhengServer.Enums.Rogue;
using EggLink.DanhengServer.Enums.TournRogue;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournRoom.json")]
public class RogueTournRoomExcel : ExcelResource
{
    public uint RogueRoomID { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public RogueTournRoomTypeEnum RogueRoomType { get; set; }


    [JsonConverter(typeof(StringEnumConverter))]
    public RogueTournModeEnum RogueTournMode { get; set; }


    [JsonConverter(typeof(StringEnumConverter))]
    public RogueTournVariantTypeEnum VariantType { get; set; }


    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)RogueRoomID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournRoomData.Add(RogueRoomID, this);
    }
}