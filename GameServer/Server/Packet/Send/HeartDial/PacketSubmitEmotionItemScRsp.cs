using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.HeartDial;

public class PacketSubmitEmotionItemScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>SubmitEmotionItemScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketSubmitEmotionItemScRsp(uint scriptId) : base(CmdIds.SubmitEmotionItemScRsp)
    {
        var proto = new SubmitEmotionItemScRsp
        {
            ScriptId = scriptId
        };

        SetData(proto);
    }
}