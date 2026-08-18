using EggLink.DanhengServer.GameServer.Game.RogueMagic.Adventure;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueCommon;

public class PacketPrepareRogueAdventureRoomScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>PrepareRogueAdventureRoomScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketPrepareRogueAdventureRoomScRsp(RogueMagicAdventureInstance instance) : base(
        CmdIds.PrepareRogueAdventureRoomScRsp)
    {
        var proto = new PrepareRogueAdventureRoomScRsp
        {
            AdventureRoomInfo = instance.ToProto()
        };

        SetData(proto);
    }


    /// <summary>
    /// 构造 <c>PrepareRogueAdventureRoomScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketPrepareRogueAdventureRoomScRsp(Retcode retcode) : base(CmdIds.PrepareRogueAdventureRoomScRsp)
    {
        var proto = new PrepareRogueAdventureRoomScRsp
        {
            Retcode = (uint)retcode
        };

        SetData(proto);
    }
}