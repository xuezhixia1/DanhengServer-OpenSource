namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("PlayerLevelConfig.json")]
public class PlayerLevelConfigExcel : ExcelResource
{
    public int Level { get; set; }
    public int PlayerExp { get; set; }
    public int StaminaLimit { get; set; }
    public int LevelRewardID { get; set; }

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return Level;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.PlayerLevelConfigData.Add(Level, this);
    }
}