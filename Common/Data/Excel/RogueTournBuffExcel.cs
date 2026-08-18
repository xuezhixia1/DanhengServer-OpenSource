using EggLink.DanhengServer.Data.Custom;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournBuff.json")]
public class RogueTournBuffExcel : BaseRogueBuffExcel
{
    public bool IsInHandbook { get; set; }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueBuffData.TryAdd(GetId(), this);
    }
}