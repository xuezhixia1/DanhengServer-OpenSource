using EggLink.DanhengServer.GameServer.Game.RogueMagic;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueMagic;

public class PacketRogueMagicSettleScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueMagicSettleScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueMagicSettleScRsp(RogueMagicInstance instance) : base(CmdIds.RogueMagicSettleScRsp)
    {
        var proto = new RogueMagicSettleScRsp
        {
            RogueTournCurSceneInfo = instance.ToCurSceneInfo(),
            TournFinishInfo = new RogueMagicFinishInfo
            {
                RogueTournCurInfo = instance.ToProto(),
                RogueLineupInfo = instance.Player.LineupManager!.GetCurLineup()!.ToProto()
            }
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>RogueMagicSettleScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRogueMagicSettleScRsp() : base(CmdIds.RogueMagicSettleScRsp)
    {
        var proto = new RogueMagicSettleScRsp
        {
            Retcode = 1
        };

        SetData(proto);
    }
}