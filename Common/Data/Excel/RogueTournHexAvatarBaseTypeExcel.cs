namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("RogueTournHexAvatarBaseType.json")]
public class RogueTournHexAvatarBaseTypeExcel : ExcelResource
{
    public int MiracleID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MiracleID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.RogueTournHexAvatarBaseTypeData.TryAdd(MiracleID, this);
    }
}