using EggLink.DanhengServer.Data.Config.Rogue;
using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueNPC.json,RogueTournNPC.json", true)]
public class RogueNPCExcel : ExcelResource
{
    public int RogueNPCID { get; set; }
    public string NPCJsonPath { get; set; } = string.Empty;

    [JsonIgnore] public RogueNPCConfigInfo? RogueNpcConfig { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return RogueNPCID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueNPCData.TryAdd(RogueNPCID, this);
    }

    /// <summary>
    /// 判断是否可以执行 <c>UseInVer</c>。
    /// </summary>
    public bool CanUseInVer(int version)
    {
        return RogueNpcConfig != null;
    }
}