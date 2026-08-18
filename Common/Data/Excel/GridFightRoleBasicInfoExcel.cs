namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightRoleBasicInfo.json")]
public class GridFightRoleBasicInfoExcel : ExcelResource
{
    public uint ID { get; set; }
    public uint SpecialAvatarID { get; set; }
    public uint AvatarID { get; set; }
    public uint SeasonID { get; set; }
    public uint Rarity { get; set; }
    public List<uint> TraitList { get; set; } = [];
    public List<string> RoleSavedValueList { get; set; } = [];
    public bool IsInPool { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)ID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightRoleBasicInfoData.TryAdd(ID, this);
    }
}