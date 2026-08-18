using EggLink.DanhengServer.Proto;
using Google.Protobuf;

namespace EggLink.DanhengServer.Kcp;

public class HandshakePacket : BasePacket
{
    /// <summary>
    /// 初始化 <c>HandshakePacket</c> 实例。
    /// </summary>
    public HandshakePacket(byte[] data) : base(CmdIds.ClientDownloadDataScNotify)
    {
        var downloadData = new ClientDownloadData
        {
            Data = ByteString.CopyFrom(data),
            Version = 81,
            Time = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds
        };
        var notify = new ClientDownloadDataScNotify
        {
            DownloadData = downloadData
        };

        SetData(notify);
    }

    /// <summary>
    /// 初始化 <c>HandshakePacket</c> 实例。
    /// </summary>
    public HandshakePacket(string base64) : base(CmdIds.ClientDownloadDataScNotify)
    {
        SetData(Convert.FromBase64String(base64));
    }
}