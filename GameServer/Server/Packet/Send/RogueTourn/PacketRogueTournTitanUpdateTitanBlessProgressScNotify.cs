using EggLink.DanhengServer.GameServer.Game.RogueTourn;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueTourn;

public class PacketRogueTournTitanUpdateTitanBlessProgressScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>RogueTournTitanUpdateTitanBlessProgressScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketRogueTournTitanUpdateTitanBlessProgressScNotify(RogueTournInstance inst) : base(
        CmdIds.RogueTournTitanUpdateTitanBlessProgressScNotify)
    {
        var proto = new RogueTournTitanUpdateTitanBlessProgressScNotify
        {
            TitanBlessProgress = (uint)inst.TitanProgress
        };

        SetData(proto);
    }
}