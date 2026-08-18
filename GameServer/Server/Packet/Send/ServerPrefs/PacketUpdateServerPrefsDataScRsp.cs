using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ServerPrefs;

public class PacketUpdateServerPrefsDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>UpdateServerPrefsDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketUpdateServerPrefsDataScRsp(uint prefsId) : base(CmdIds.UpdateServerPrefsDataScRsp)
    {
        var proto = new UpdateServerPrefsDataScRsp
        {
            ServerPrefsId = prefsId
        };

        SetData(proto);
    }
}