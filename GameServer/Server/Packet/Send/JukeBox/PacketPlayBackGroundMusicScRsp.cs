using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.JukeBox;

public class PacketPlayBackGroundMusicScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>PlayBackGroundMusicScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketPlayBackGroundMusicScRsp(uint musicId) : base(CmdIds.PlayBackGroundMusicScRsp)
    {
        var proto = new PlayBackGroundMusicScRsp
        {
            PlayMusicId = musicId,
            CurrentMusicId = musicId
        };

        SetData(proto);
    }
}