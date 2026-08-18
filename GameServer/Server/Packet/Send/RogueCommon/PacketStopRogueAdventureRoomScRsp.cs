using EggLink.DanhengServer.GameServer.Game.RogueMagic.Adventure;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueCommon;

public class PacketStopRogueAdventureRoomScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>StopRogueAdventureRoomScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketStopRogueAdventureRoomScRsp(RogueMagicAdventureInstance instance) : base(
        CmdIds.StopRogueAdventureRoomScRsp)
    {
        var proto = new StopRogueAdventureRoomScRsp
        {
            AdventureRoomInfo = instance.ToProto()
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>StopRogueAdventureRoomScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketStopRogueAdventureRoomScRsp(Retcode ret) : base(
        CmdIds.StopRogueAdventureRoomScRsp)
    {
        var proto = new StopRogueAdventureRoomScRsp
        {
            Retcode = (uint)ret
        };

        SetData(proto);
    }
}