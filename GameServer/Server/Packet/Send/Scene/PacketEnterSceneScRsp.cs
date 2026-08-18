using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketEnterSceneScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>EnterSceneScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketEnterSceneScRsp(bool overMapTp = false, bool tpByMap = false, int storyLineId = 0) : base(
        CmdIds.EnterSceneScRsp)
    {
        var proto = new EnterSceneScRsp
        {
            GameStoryLineId = (uint)storyLineId,
            IsCloseMap = tpByMap,
            IsOverMap = overMapTp
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>EnterSceneScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketEnterSceneScRsp(Retcode retcode) : base(
        CmdIds.EnterSceneScRsp)
    {
        var proto = new EnterSceneScRsp
        {
            Retcode = (uint)retcode
        };

        SetData(proto);
    }
}