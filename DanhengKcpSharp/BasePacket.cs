using EggLink.DanhengServer.Util;
using Google.Protobuf;

namespace EggLink.DanhengServer.Kcp;

public class BasePacket(ushort cmdId)
{
    private const uint HEADER_CONST = 0x9d74c714;
    private const uint TAIL_CONST = 0xd7a152c8;

    public ushort CmdId { get; set; } = cmdId;
    public byte[] Data { get; set; } = [];

    /// <summary>
    /// 设置 <c>Data</c>。
    /// </summary>
    public void SetData(byte[] data)
    {
        Data = data;
    }

    /// <summary>
    /// 设置 <c>Data</c>。
    /// </summary>
    public void SetData(IMessage message)
    {
        Data = message.ToByteArray();
    }

    /// <summary>
    /// 设置 <c>Data</c>。
    /// </summary>
    public void SetData(string base64)
    {
        SetData(Convert.FromBase64String(base64));
    }

    /// <summary>
    /// 构建 <c>Packet</c>。
    /// </summary>
    public byte[] BuildPacket()
    {
        using MemoryStream? ms = new();
        using BinaryWriter? bw = new(ms);

        bw.WriteUInt32BE(HEADER_CONST);
        bw.WriteUInt16BE(CmdId);
        bw.WriteUInt16BE(0);
        bw.WriteUInt32BE((uint)Data.Length);
        if (Data.Length > 0) bw.Write(Data);
        bw.WriteUInt32BE(TAIL_CONST);

        var packet = ms.ToArray();

        return packet;
    }
}