using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;

public class PacketRetcodeNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>RetcodeNotify</c> 协议包并写入数据。
    /// </summary>
    public PacketRetcodeNotify(Retcode retcode) : base(CmdIds.RetcodeNotify)
    {
        var proto = new RetcodeNotify
        {
            Retcode = retcode // original proto is uint, i modify it to Retcode enum
        };

        SetData(proto);
    }
}