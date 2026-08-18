using EggLink.DanhengServer.Enums.Rogue;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EggLink.DanhengServer.Data.Config.Rogue;

public class RogueNPCConfigInfo
{
    [JsonConverter(typeof(StringEnumConverter))]
    public RogueDialogueTypeEnum DialogueType { get; set; }

    public List<RogueNPCDialogueConfigInfo> DialogueList { get; set; } = [];

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public void Loaded()
    {
        if (DialogueList.Count == 0) return;

        foreach (var info in DialogueList) info.Loaded();
    }
}