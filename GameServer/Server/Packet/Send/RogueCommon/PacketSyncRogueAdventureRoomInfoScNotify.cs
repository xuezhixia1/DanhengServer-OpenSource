using EggLink.DanhengServer.GameServer.Game.RogueMagic.Adventure;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueCommon;

public class PacketSyncRogueAdventureRoomInfoScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>SyncRogueAdventureRoomInfoScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketSyncRogueAdventureRoomInfoScNotify(RogueMagicAdventureInstance instance) : base(
        CmdIds.SyncRogueAdventureRoomInfoScNotify)
    {
        var proto = new SyncRogueAdventureRoomInfoScNotify
        {
            AdventureRoomInfo = instance.ToProto()
        };

        SetData(proto);
    }
}