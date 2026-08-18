using EggLink.DanhengServer.Data;
using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Pet;

public class PacketGetPetDataScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetPetDataScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetPetDataScRsp(PlayerInstance player) : base(CmdIds.GetPetDataScRsp)
    {
        var proto = new GetPetDataScRsp
        {
            CurPetId = (uint)player.Data.Pet
        };

        foreach (var pet in GameData.PetData.Values) proto.UnlockedPetId.Add((uint)pet.PetID);

        SetData(proto);
    }
}