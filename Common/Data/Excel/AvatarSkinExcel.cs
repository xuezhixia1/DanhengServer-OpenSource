namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("AvatarSkin.json")]
public class AvatarSkinExcel : ExcelResource
{
    public int ID { get; set; }
    public int AvatarID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.AvatarSkinData[ID] = this;
    }
}