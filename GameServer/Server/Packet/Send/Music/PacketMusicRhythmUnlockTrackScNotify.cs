using EggLink.DanhengServer.Data;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Music;

public class PacketMusicRhythmUnlockTrackScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>MusicRhythmUnlockTrackScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketMusicRhythmUnlockTrackScNotify() : base(CmdIds.MusicRhythmUnlockTrackScNotify)
    {
        var proto = new MusicRhythmUnlockTrackScNotify();

        foreach (var sfx in GameData.MusicRhythmTrackData.Values) proto.TrackUnlockList.Add((uint)sfx.GetId());

        SetData(proto);
    }
}