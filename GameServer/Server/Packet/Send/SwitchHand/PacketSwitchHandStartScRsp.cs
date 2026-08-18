using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.SwitchHand;

public class PacketSwitchHandStartScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SwitchHandStartScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSwitchHandStartScRsp(uint configId) : base(CmdIds.SwitchHandStartScRsp)
    {
        var proto = new SwitchHandStartScRsp
        {
            ConfigId = configId
        };

        SetData(proto);
    }
}