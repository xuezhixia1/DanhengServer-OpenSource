using EggLink.DanhengServer.Database.Scene;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.SwitchHand;

public class PacketSwitchHandDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SwitchHandDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSwitchHandDataScRsp(SwitchHandInfo info) : base(CmdIds.SwitchHandDataScRsp)
    {
        var proto = new SwitchHandDataScRsp
        {
            TargetHandInfo = { info.ToProto() }
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>SwitchHandDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSwitchHandDataScRsp(List<SwitchHandInfo> infos) : base(CmdIds.SwitchHandDataScRsp)
    {
        var proto = new SwitchHandDataScRsp
        {
            TargetHandInfo = { infos.Select(x => x.ToProto()) }
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>SwitchHandDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSwitchHandDataScRsp(Retcode code) : base(CmdIds.SwitchHandDataScRsp)
    {
        var proto = new SwitchHandDataScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }
}