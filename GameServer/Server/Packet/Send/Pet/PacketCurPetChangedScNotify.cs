using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Pet;

public class PacketCurPetChangedScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>CurPetChangedScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketCurPetChangedScNotify(uint newPetId) : base(CmdIds.CurPetChangedScNotify)
    {
        var proto = new CurPetChangedScNotify
        {
            CurPetId = newPetId
        };

        SetData(proto);
    }
}