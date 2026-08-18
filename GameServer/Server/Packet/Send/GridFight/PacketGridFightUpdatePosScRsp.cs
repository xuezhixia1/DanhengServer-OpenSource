using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;
using Google.Protobuf.Collections;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.GridFight;

public class PacketGridFightUpdatePosScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>GridFightUpdatePosScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketGridFightUpdatePosScRsp(Retcode code, RepeatedField<GridFightPosInfo> list) : base(CmdIds.GridFightUpdatePosScRsp)
    {
        var proto = new GridFightUpdatePosScRsp
        {
            Retcode = (uint)code,
            GridFightPosInfoList = { list }
        };

        SetData(proto);
    }
}