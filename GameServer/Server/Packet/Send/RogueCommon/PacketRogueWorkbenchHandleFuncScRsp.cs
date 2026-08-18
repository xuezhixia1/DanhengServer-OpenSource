using EggLink.DanhengServer.GameServer.Game.RogueTourn.Scene;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueCommon;

public class PacketRogueWorkbenchHandleFuncScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueWorkbenchHandleFuncScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueWorkbenchHandleFuncScRsp(Retcode retcode, uint funcId, RogueWorkbenchFunc? func) : base(
        CmdIds.RogueWorkbenchHandleFuncScRsp)
    {
        var proto = new RogueWorkbenchHandleFuncScRsp
        {
            Retcode = (uint)retcode,
            FuncId = funcId
        };

        if (func != null) proto.TargetFuncInfo = func.ToProto();

        SetData(proto);
    }
}