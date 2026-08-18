using EggLink.DanhengServer.GameServer.Game.Rogue;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Rogue;

public class PacketGetRogueTalentInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetRogueTalentInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetRogueTalentInfoScRsp() : base(CmdIds.GetRogueTalentInfoScRsp)
    {
        var proto = new GetRogueTalentInfoScRsp
        {
            TalentInfoList = RogueManager.ToTalentProto()
        };

        SetData(proto);
    }
}