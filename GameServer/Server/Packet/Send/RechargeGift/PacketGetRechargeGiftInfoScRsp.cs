using EggLink.DanhengServer.Data;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RechargeGift;

public class PacketGetRechargeGiftInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetRechargeGiftInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetRechargeGiftInfoScRsp() : base(CmdIds.GetRechargeGiftInfoScRsp)
    {
        var proto = new GetRechargeGiftInfoScRsp
        {
            RechargeBenefitList =
            {
                GameData.RechargeGiftConfigData.Values.Select(x => new RechargeGiftInfo
                {
                    GiftType = (uint)x.GiftType,
                    EndTime = uint.MaxValue,
                    GiftDataList =
                    {
                        x.GiftIDList.Select(h => new RechargeGiftData
                        {
                            Status = RechargeGiftData.Types.RechargeGiftStatus.Received,
                            Index = (uint)x.GiftIDList.IndexOf(h)
                        })
                    }
                })
            }
        };

        SetData(proto);
    }
}