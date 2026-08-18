using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Fight;

public class PacketFightEnterScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>FightEnterScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketFightEnterScRsp(Retcode code) : base(CmdIds.FightEnterScRsp)
    {
        var proto = new FightEnterScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>FightEnterScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketFightEnterScRsp(ulong keySeed) : base(CmdIds.FightEnterScRsp)
    {
        var proto = new FightEnterScRsp
        {
            SecretKeySeed = keySeed,
            ServerTimestampMs = (ulong)Extensions.GetUnixMs()
        };

        SetData(proto);
    }
}