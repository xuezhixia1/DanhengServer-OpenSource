using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketSetGroupCustomSaveDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SetGroupCustomSaveDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetGroupCustomSaveDataScRsp(uint entryId, uint groupId) : base(CmdIds.SetGroupCustomSaveDataScRsp)
    {
        var proto = new SetGroupCustomSaveDataScRsp
        {
            EntryId = entryId,
            GroupId = groupId
        };
        SetData(proto);
    }
}