namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("BattleCollegeConfig.json")]
public class BattleCollegeConfigExcel : ExcelResource
{
    public List<int> TrialAvatarList { get; set; } = [];
    public string VideoCoverPath { get; set; } = string.Empty;
    public List<int> AimList { get; set; } = [];
    public int TutorialID { get; set; }
    public int BattleAreaGroupID { get; set; }
    public int StageIntroDescIDList { get; set; }
    public int BattleAreaID { get; set; }
    public int FloorID { get; set; }
    public int RewardID { get; set; }
    public int TutorialTypeGroupID { get; set; }
    public int StageID { get; set; }
    public int PlaneID { get; set; }
    public int VideoAssetID { get; set; }
    public HashName StageIntroTitle { get; set; } = new();
    public int SortID { get; set; }
    public int ID { get; set; }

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
        GameData.BattleCollegeConfigData.TryAdd(ID, this);
    }
}