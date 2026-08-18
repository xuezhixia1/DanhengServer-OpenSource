using EggLink.DanhengServer.Database.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;
using Google.Protobuf;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.ServerPrefs;

public class PacketGetServerPrefsDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetServerPrefsDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetServerPrefsDataScRsp(ServerPrefsInfo? info, uint id) : base(CmdIds.GetServerPrefsDataScRsp)
    {
        var proto = new GetServerPrefsDataScRsp
        {
            ServerPrefs = info?.ToProto() ?? new Proto.ServerPrefs
            {
                Data = ByteString.Empty,
                ServerPrefsId = id
            }
        };

        SetData(proto);
    }
}