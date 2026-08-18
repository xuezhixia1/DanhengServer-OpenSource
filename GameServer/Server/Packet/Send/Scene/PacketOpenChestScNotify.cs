using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketOpenChestScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>OpenChestScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketOpenChestScNotify(int chestId) : base(CmdIds.OpenChestScNotify)
    {
        var proto = new OpenChestScNotify
        {
            ChestId = (uint)chestId
        };

        SetData(proto);
    }
}