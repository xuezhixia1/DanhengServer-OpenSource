namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("ContentPackageConfig.json")]
public class ContentPackageConfigExcel : ExcelResource
{
    public int ContentID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ContentID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.ContentPackageConfigData.Add(ContentID, this);
    }
}