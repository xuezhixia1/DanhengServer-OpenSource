using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Pet;

public class PacketRecallPetScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>RecallPetScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketRecallPetScRsp(uint newPetId) : base(CmdIds.RecallPetScRsp)
    {
        var proto = new RecallPetScRsp
        {
            CurPetId = newPetId,
            SelectPetId = 0
        };

        SetData(proto);
    }
}