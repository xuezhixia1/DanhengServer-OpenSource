namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("PamSkinConfig.json")]
public class PamSkinConfigExcel : ExcelResource
{
    public int SkinID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return SkinID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.PamSkinConfigData.Add(SkinID, this);
    }
}