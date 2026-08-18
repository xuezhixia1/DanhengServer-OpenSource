using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;

public class PacketGetLevelRewardScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetLevelRewardScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetLevelRewardScRsp(uint level, List<ItemData> reward) : base(CmdIds.GetLevelRewardScRsp)
    {
        var proto = new GetLevelRewardScRsp
        {
            Level = level,
            Reward = new ItemList()
        };

        foreach (var item in reward) proto.Reward.ItemList_.Add(item.ToProto());

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>GetLevelRewardScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetLevelRewardScRsp(Retcode retCode) : base(CmdIds.GetLevelRewardScRsp)
    {
        var proto = new GetLevelRewardScRsp
        {
            Retcode = (uint)retCode
        };

        SetData(proto);
    }
}