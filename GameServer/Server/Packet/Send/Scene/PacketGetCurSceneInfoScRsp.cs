using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketGetCurSceneInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetCurSceneInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetCurSceneInfoScRsp(PlayerInstance player) : base(CmdIds.GetCurSceneInfoScRsp)
    {
        var proto = new GetCurSceneInfoScRsp
        {
            Scene = player.SceneInstance!.ToProto()
        };

        SetData(proto);
    }
}