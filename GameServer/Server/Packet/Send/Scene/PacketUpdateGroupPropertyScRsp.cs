using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketUpdateGroupPropertyScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>UpdateGroupPropertyScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketUpdateGroupPropertyScRsp(Retcode code) : base(CmdIds.UpdateGroupPropertyScRsp)
    {
        var proto = new UpdateGroupPropertyScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>UpdateGroupPropertyScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketUpdateGroupPropertyScRsp(GroupPropertyRefreshData data, UpdateGroupPropertyCsReq req) : base(
        CmdIds.UpdateGroupPropertyScRsp)
    {
        var proto = new UpdateGroupPropertyScRsp
        {
            DimensionId = req.DimensionId,
            FloorId = req.FloorId,
            GroupId = (uint)data.GroupId,
            GroupNewPropertyValue = data.NewValue,
            GroupOldPropertyValue = data.OldValue,
            GroupPropertyName = data.PropertyName
        };

        SetData(proto);
    }
}