using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Message;

public class PacketGetNpcMessageGroupScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetNpcMessageGroupScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetNpcMessageGroupScRsp(IEnumerable<uint> contactIdList, PlayerInstance instance) : base(
        CmdIds.GetNpcMessageGroupScRsp)
    {
        var proto = new GetNpcMessageGroupScRsp();

        foreach (var contactId in contactIdList)
        {
            var contact = instance.MessageManager!.GetMessageGroup((int)contactId);

            proto.MessageGroupList.AddRange(contact);
        }

        SetData(proto);
    }
}