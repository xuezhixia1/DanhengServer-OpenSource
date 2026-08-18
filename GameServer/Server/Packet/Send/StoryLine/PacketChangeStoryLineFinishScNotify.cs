using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.StoryLine;

public class PacketChangeStoryLineFinishScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>ChangeStoryLineFinishScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketChangeStoryLineFinishScNotify(int curId, ChangeStoryLineAction reason) : base(
        CmdIds.ChangeStoryLineFinishScNotify)
    {
        var proto = new ChangeStoryLineFinishScNotify
        {
            Action = reason,
            CurStoryLineId = (uint)curId
        };

        SetData(proto);
    }
}