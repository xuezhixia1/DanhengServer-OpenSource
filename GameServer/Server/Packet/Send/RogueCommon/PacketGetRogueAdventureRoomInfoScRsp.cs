using EggLink.DanhengServer.GameServer.Game.RogueMagic.Adventure;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.RogueCommon;

public class PacketGetRogueAdventureRoomInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetRogueAdventureRoomInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetRogueAdventureRoomInfoScRsp(RogueMagicAdventureInstance instance) : base(
        CmdIds.GetRogueAdventureRoomInfoScRsp)
    {
        var proto = new GetRogueAdventureRoomInfoScRsp
        {
            AdventureRoomInfo = instance.ToProto()
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>GetRogueAdventureRoomInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetRogueAdventureRoomInfoScRsp(Retcode retcode) : base(CmdIds.GetRogueAdventureRoomInfoScRsp)
    {
        var proto = new GetRogueAdventureRoomInfoScRsp
        {
            Retcode = (uint)retcode
        };

        SetData(proto);
    }
}