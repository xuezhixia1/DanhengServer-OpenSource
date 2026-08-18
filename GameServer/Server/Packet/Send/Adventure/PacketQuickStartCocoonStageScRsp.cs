using EggLink.DanhengServer.GameServer.Game.Battle;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Adventure;

public class PacketQuickStartCocoonStageScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>QuickStartCocoonStageScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketQuickStartCocoonStageScRsp() : base(CmdIds.QuickStartCocoonStageScRsp)
    {
        var rsp = new QuickStartCocoonStageScRsp
        {
            Retcode = 1
        };

        SetData(rsp);
    }

    /// <summary>
    /// 构造 <c>QuickStartCocoonStageScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketQuickStartCocoonStageScRsp(BattleInstance battle, int cocoonId, int wave) : base(
        CmdIds.QuickStartCocoonStageScRsp)
    {
        var rsp = new QuickStartCocoonStageScRsp
        {
            CocoonId = (uint)cocoonId,
            CocoonChallengeTimes = (uint)wave,
            BattleInfo = battle.ToProto()
        };

        SetData(rsp);
    }
}