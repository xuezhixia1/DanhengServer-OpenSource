using EggLink.DanhengServer.Data.Custom;
using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournBuffGroup.json")]
public class RogueTournBuffGroupExcel : BaseRogueBuffGroupExcel
{
    public int RogueBuffGroupID { get; set; }
    public List<int> RogueBuffDrop { get; set; } = [];

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GroupId = RogueBuffGroupID;
        GameData.RogueBuffGroupData.Add(GetId(), this);
        LoadBuff();
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        LoadBuff();
    }

    /// <summary>
    /// 加载 <c>Buff</c> 数据。
    /// </summary>
    public void LoadBuff()
    {
        if (IsLoaded) return;
        var count = 0;
        foreach (var buffId in RogueBuffDrop)
        {
            List<RogueTournBuffExcel> buffs =
            [
                .. GameData.RogueBuffData.Where(x => x.Value is RogueTournBuffExcel).Select(x =>
                    (x.Value as RogueTournBuffExcel)!).ToList()
            ];
            if (buffs.FirstOrDefault(x => x.RogueBuffTag == buffId) is { } buff)
            {
                BuffList.SafeAdd(buff);
                count++;
            }
            else
            {
                // might is group id
                if (!GameData.RogueBuffGroupData.TryGetValue(buffId, out var group)) continue;
                if (group is not RogueTournBuffGroupExcel e) continue;
                e.LoadBuff();
                BuffList.SafeAddRange(e.BuffList);
                count++;
            }
        }

        if (count == RogueBuffDrop.Count) IsLoaded = true;
    }
}