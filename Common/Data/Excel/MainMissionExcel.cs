using EggLink.DanhengServer.Database.Player;
using EggLink.DanhengServer.Database.Quests;
using EggLink.DanhengServer.Enums;
using EggLink.DanhengServer.Enums.Mission;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using MissionInfo = EggLink.DanhengServer.Data.Config.MissionInfo;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MainMission.json")]
public class MainMissionExcel : ExcelResource
{
    public int MainMissionID { get; set; }
    public HashName Name { get; set; } = new();

    [JsonConverter(typeof(StringEnumConverter))]
    public OperationEnum TakeOperation { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public OperationEnum BeginOperation { get; set; }

    public List<MissionParam> TakeParam { get; set; } = [];
    public List<MissionParam> BeginParam { get; set; } = [];
    public int RewardID { get; set; }
    public List<int> SubRewardList { get; set; } = [];

    [JsonIgnore] public MissionInfo MissionInfo { get; protected set; } = new();
    [JsonIgnore] public List<int> SubMissionIds { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MainMissionID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MainMissionData[GetId()] = this;
    }

    /// <summary>
    /// 设置 <c>MissionInfo</c>。
    /// </summary>
    public void SetMissionInfo(MissionInfo missionInfo)
    {
        MissionInfo = missionInfo;
        if (missionInfo != null)
            foreach (var sub in missionInfo.SubMissionList)
            {
                SubMissionIds.Add(sub.ID);
                GameData.SubMissionInfoData[sub.ID] = new SubMissionData(sub.ID)
                {
                    MainMissionId = MainMissionID,
                    MainMissionInfo = MissionInfo,
                    SubMissionInfo = sub
                };
            }
    }

    /// <summary>
    /// 判断是否为 <c>Equal</c>。
    /// </summary>
    public bool IsEqual(MissionData data)
    {
        var result = TakeOperation == OperationEnum.And;
        foreach (var param in TakeParam)
            if (param.IsEqual(data))
            {
                if (TakeOperation != OperationEnum.And) return true;
            }
            else
            {
                if (TakeOperation == OperationEnum.And) return false;
            }

        return result;
    }
}

public class MissionParam
{
    [JsonConverter(typeof(StringEnumConverter))]
    public MissionTakeTypeEnum Type { get; set; }

    public int Value { get; set; }

    /// <summary>
    /// 判断是否为 <c>Equal</c>。
    /// </summary>
    public bool IsEqual(MissionData data)
    {
        switch (Type)
        {
            case MissionTakeTypeEnum.Auto:
                return true;
            case MissionTakeTypeEnum.PlayerLevel:
                return PlayerData.GetPlayerByUid(data.Uid)!.Level >= Value;
            case MissionTakeTypeEnum.WorldLevel:
                return PlayerData.GetPlayerByUid(data.Uid)!.WorldLevel >= Value;
            case MissionTakeTypeEnum.MultiSequence:
                var value = data.GetMainMissionStatus(Value);
                return value == MissionPhaseEnum.Finish;
            default:
                return false;
        }
    }
}