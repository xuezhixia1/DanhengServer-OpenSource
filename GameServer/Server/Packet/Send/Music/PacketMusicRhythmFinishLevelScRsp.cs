using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Music;

public class PacketMusicRhythmFinishLevelScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>MusicRhythmFinishLevelScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketMusicRhythmFinishLevelScRsp(uint curLevel) : base(CmdIds.MusicRhythmFinishLevelScRsp)
    {
        var proto = new MusicRhythmFinishLevelScRsp
        {
            LevelId = curLevel
        };

        SetData(proto);
    }
}