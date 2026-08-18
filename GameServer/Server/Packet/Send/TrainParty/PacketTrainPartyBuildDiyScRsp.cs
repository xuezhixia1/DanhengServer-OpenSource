using EggLink.DanhengServer.Database.TrainParty;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.TrainParty;

public class PacketTrainPartyBuildDiyScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>TrainPartyBuildDiyScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketTrainPartyBuildDiyScRsp(TrainAreaInfo? area) : base(CmdIds.TrainPartyBuildDiyScRsp)
    {
        var proto = area == null
            ? new TrainPartyBuildDiyScRsp
            {
                Retcode = (uint)Retcode.RetTrainPartyDiyTagNotMatch
            }
            : new TrainPartyBuildDiyScRsp
            {
                AreaId = (uint)area.AreaId,
                DynamicInfo =
                {
                    area.DynamicInfo.Select(x => new AreaDynamicInfo
                    {
                        DiceSlotId = (uint)x.Key,
                        DiyDynamicId = (uint)x.Value
                    })
                }
                //FFLPKLLDHLM = {new CIKOHJNAGON  // TODO update
                //{
                //    AreaId = (uint)area.AreaId,
                //    KCJBMKJLFBA = area.DynamicInfo.Select(x => new AreaDynamicInfo
                //    {
                //        DiceSlotId = (uint)x.Key,
                //        DiyDynamicId = (uint)x.Value
                //    }).First(),
                //}}
            };

        SetData(proto);
    }
}