using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Music;

public class PacketMusicRhythmStartLevelScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>MusicRhythmStartLevelScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketMusicRhythmStartLevelScRsp(uint levelId) : base(CmdIds.MusicRhythmStartLevelScRsp)
    {
        var proto = new MusicRhythmStartLevelScRsp
        {
            LevelId = levelId
        };

        SetData(proto);
    }
}