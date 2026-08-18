using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketEnhanceRogueBuffScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>EnhanceRogueBuffScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketEnhanceRogueBuffScRsp(uint buffId) : base(CmdIds.EnhanceRogueBuffScRsp)
    {
        var proto = new EnhanceRogueBuffScRsp
        {
            RogueBuff = new RogueBuff
            {
                BuffId = buffId,
                Level = 2
            },
            IsSucc = true
        };

        SetData(proto);
    }
}