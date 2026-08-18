using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Tutorial;

public class PacketGetTutorialScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetTutorialScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetTutorialScRsp(PlayerInstance player) : base(CmdIds.GetTutorialScRsp)
    {
        var proto = new GetTutorialScRsp();

        foreach (var item in player.TutorialData!.Tutorials)
            proto.TutorialList.Add(new Proto.Tutorial
            {
                Id = (uint)item.Key,
                Status = item.Value
            });
        SetData(proto);
    }
}