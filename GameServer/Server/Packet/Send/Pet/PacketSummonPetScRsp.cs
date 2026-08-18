using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Pet;

public class PacketSummonPetScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SummonPetScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSummonPetScRsp(int curPetId, uint newPetId) : base(CmdIds.SummonPetScRsp)
    {
        var proto = new SummonPetScRsp
        {
            CurPetId = (uint)curPetId,
            SelectPetId = newPetId
        };

        SetData(proto);
    }
}