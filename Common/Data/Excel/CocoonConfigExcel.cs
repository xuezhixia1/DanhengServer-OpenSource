namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("CocoonConfig.json")]
public class CocoonConfigExcel : ExcelResource
{
    public int ID { get; set; }
    public int MappingInfoID { get; set; }
    public int WorldLevel { get; set; }
    public int PropID { get; set; }
    public int StaminaCost { get; set; }
    public int MaxWave { get; set; }
    public List<int> StageIDList { get; set; } = [];
    public List<int> DropList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ID * 100 + WorldLevel;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.CocoonConfigData.Add(GetId(), this);
    }
}