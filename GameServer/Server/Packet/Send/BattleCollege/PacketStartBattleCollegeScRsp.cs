using EggLink.DanhengServer.GameServer.Game.Battle;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.BattleCollege;

public class PacketStartBattleCollegeScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>StartBattleCollegeScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketStartBattleCollegeScRsp(uint id, Retcode retCode, BattleInstance? instance) : base(
        CmdIds.StartBattleCollegeScRsp)
    {
        var proto = new StartBattleCollegeScRsp
        {
            Retcode = (uint)retCode,
            Id = id
        };

        if (instance != null)
            proto.BattleInfo = instance.ToProto();

        SetData(proto);
    }
}