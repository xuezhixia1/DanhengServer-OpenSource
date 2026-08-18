using EggLink.DanhengServer.Database.Scene;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.SwitchHand;

public class PacketSwitchHandResetHandPosScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SwitchHandResetHandPosScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSwitchHandResetHandPosScRsp(SwitchHandInfo info) : base(CmdIds.SwitchHandResetHandPosScRsp)
    {
        var proto = new SwitchHandResetHandPosScRsp
        {
            TargetHandInfo = info.ToProto()
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>SwitchHandResetHandPosScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSwitchHandResetHandPosScRsp(Retcode ret) : base(CmdIds.SwitchHandResetHandPosScRsp)
    {
        var proto = new SwitchHandResetHandPosScRsp
        {
            Retcode = (uint)ret
        };

        SetData(proto);
    }
}