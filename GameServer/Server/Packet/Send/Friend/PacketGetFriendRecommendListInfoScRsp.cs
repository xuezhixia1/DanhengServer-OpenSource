using EggLink.DanhengServer.Database.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Friend;

public class PacketGetFriendRecommendListInfoScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GetFriendRecommendListInfoScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGetFriendRecommendListInfoScRsp(List<PlayerData> friends)
        : base(CmdIds.GetFriendRecommendListInfoScRsp)
    {
        var proto = new GetFriendRecommendListInfoScRsp
        {
            PlayerInfoList =
            {
                friends.Select(x => new FriendRecommendInfo
                {
                    PlayerInfo = x.ToSimpleProto(FriendOnlineStatus.Online)
                })
            }
        };

        SetData(proto);
    }
}