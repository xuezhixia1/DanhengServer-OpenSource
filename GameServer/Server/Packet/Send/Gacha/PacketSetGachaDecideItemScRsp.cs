using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Gacha;

public class PacketSetGachaDecideItemScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SetGachaDecideItemScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSetGachaDecideItemScRsp(uint gachaId, List<uint> order) : base(CmdIds.SetGachaDecideItemScRsp)
    {
        var proto = new SetGachaDecideItemScRsp
        {
            DecideItemInfo = new DecideItemInfo
            {
                DecideItemOrder = { order },
                CHDOIBFEHLP = 1,
                JIGONEALCPC = { 11 }
            }
        };

        SetData(proto);
    }
}