using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Item;

public class PacketLockRelicScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>LockRelicScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketLockRelicScRsp(bool success) : base(CmdIds.LockRelicScRsp)
    {
        LockRelicScRsp proto = new();

        if (!success) proto.Retcode = (uint)Retcode.RetFail;

        SetData(proto);
    }
}