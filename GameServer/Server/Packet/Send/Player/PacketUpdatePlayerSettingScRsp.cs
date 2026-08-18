using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;

public class PacketUpdatePlayerSettingScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>UpdatePlayerSettingScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketUpdatePlayerSettingScRsp(UpdatePlayerSetting setting) : base(CmdIds.UpdatePlayerSettingScRsp)
    {
        var proto = new UpdatePlayerSettingScRsp
        {
            PlayerSetting = setting
        };

        SetData(proto);
    }
}