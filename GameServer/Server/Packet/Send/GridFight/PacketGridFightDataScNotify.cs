using EggLink.DanhengServer.GameServer.Game.GridFight.Sync;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.GridFight;

public class PacketGridFightDataScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>GridFightDataScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketGridFightDataScNotify(GridFightSrc src, List<BaseGridFightSyncData> data) : base(CmdIds.GridFightDataScNotify)
    {
        var proto = new GridFightDataScNotify
        {
            GridUpdateSrc = src,
            UpdateDynamicList = { data.Select(x => x.ToProto()) }
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>GridFightDataScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketGridFightDataScNotify(GridFightSrc src, params BaseGridFightSyncData[] data) : this(src, data.ToList())
    {
    }
}