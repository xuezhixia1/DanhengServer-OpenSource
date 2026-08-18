using EggLink.DanhengServer.GameServer.Game.Battle;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketStartCocoonStageScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>StartCocoonStageScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketStartCocoonStageScRsp() : base(CmdIds.StartCocoonStageScRsp)
    {
        var rsp = new StartCocoonStageScRsp
        {
            Retcode = 1
        };

        SetData(rsp);
    }

    /// <summary>
    /// 构造 <c>StartCocoonStageScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketStartCocoonStageScRsp(BattleInstance battle, int cocoonId, int wave) : base(
        CmdIds.StartCocoonStageScRsp)
    {
        var rsp = new StartCocoonStageScRsp
        {
            CocoonId = (uint)cocoonId,
            Wave = (uint)wave,
            BattleInfo = battle.ToProto()
        };

        SetData(rsp);
    }
}