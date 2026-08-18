namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ItemUseBuffData.json")]
public class ItemUseBuffDataExcel : ExcelResource
{
    public int UseDataID { get; set; }
    public float PreviewSkillPoint { get; set; }
    public float PreviewHPRecoveryPercent { get; set; }
    public float PreviewHPRecoveryValue { get; set; }
    public int MazeBuffID { get; set; }
    public int MazeBuffID2 { get; set; }
    public float PreviewPowerPercent { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return UseDataID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.ItemUseBuffDataData.TryAdd(UseDataID, this);
    }
}