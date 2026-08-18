using EggLink.DanhengServer.Data;
using EggLink.DanhengServer.Database;
using EggLink.DanhengServer.Database.TrainParty;
using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Game.TrainParty;

public class TrainPartyManager(PlayerInstance player) : BasePlayerManager(player)
{
    public TrainData Data { get; } =
        DatabaseHelper.Instance!.GetInstanceOrCreateNew<TrainData>(player.Uid);

    /// <summary>
    /// 设置 <c>DynamicId</c>。
    /// </summary>
    public TrainAreaInfo? SetDynamicId(int areaId, int slotId, int dynamicId)
    {
        if (!Data.Areas.TryGetValue(areaId, out var area)) return null;

        area.DynamicInfo[slotId] = dynamicId;

        return area;
    }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public TrainPartyData ToProto()
    {
        var proto = new TrainPartyData
        {
            TrainPartyInfo = ToPartyInfo(),
            PassengerInfo = ToPassenger(),
            UnlockAreaNum = 6
        };

        return proto;
    }

    /// <summary>
    /// 将当前对象转换为 <c>PartyInfo</c>。
    /// </summary>
    public TrainPartyInfo ToPartyInfo()
    {
        var proto = new TrainPartyInfo
        {
            EEBNAAPBKCN = 30,
            CurFund = (uint)Data.Fund,
            AreaList = { Data.Areas.Values.Select(x => x.ToProto()) },
            DynamicIdList = { GameData.TrainPartyDynamicConfigData.Select(x => (uint)x.Key) }
        };

        return proto;
    }

    /// <summary>
    /// 将当前对象转换为 <c>Passenger</c>。
    /// </summary>
    public static TrainPartyPassengerInfo ToPassenger()
    {
        var info = new TrainPartyPassengerInfo();
        info.PassengerInfoList.AddRange(
            GameData.TrainPartyPassengerConfigData.Select(x => new TrainPartyPassenger
            {
                PassengerId = (uint)x.Key
            })
        );
        return info;
    }
}