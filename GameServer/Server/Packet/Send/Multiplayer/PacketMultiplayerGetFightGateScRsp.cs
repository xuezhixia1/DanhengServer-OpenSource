using EggLink.DanhengServer.GameServer.Game.MultiPlayer;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Multiplayer;

public class PacketMultiplayerGetFightGateScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>MultiplayerGetFightGateScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketMultiplayerGetFightGateScRsp(Retcode code) : base(CmdIds.MultiplayerGetFightGateScRsp)
    {
        var proto = new MultiplayerGetFightGateScRsp
        {
            Retcode = (uint)code
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>MultiplayerGetFightGateScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketMultiplayerGetFightGateScRsp(BaseMultiPlayerGameRoomInstance room) : base(
        CmdIds.MultiplayerGetFightGateScRsp)
    {
        var proto = new MultiplayerGetFightGateScRsp
        {
            GateRoomId = (ulong)room.RoomId,
            Ip = ConfigManager.Config.GameServer.PublicAddress,
            Port = ConfigManager.Config.GameServer.Port
        };

        SetData(proto);
    }
}