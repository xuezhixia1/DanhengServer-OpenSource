using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;

public class PacketSetGameplayBirthdayScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SetGameplayBirthdayScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetGameplayBirthdayScRsp(uint birthday) : base(CmdIds.SetGameplayBirthdayScRsp)
    {
        var proto = new SetGameplayBirthdayScRsp
        {
            Birthday = birthday
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>SetGameplayBirthdayScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetGameplayBirthdayScRsp() : base(CmdIds.SetGameplayBirthdayScRsp)
    {
        var proto = new SetGameplayBirthdayScRsp
        {
            Retcode = 1
        };

        SetData(proto);
    }
}