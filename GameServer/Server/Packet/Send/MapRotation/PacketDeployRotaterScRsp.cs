using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.MapRotation;

public class PacketDeployRotaterScRsp : BasePacket
{
    /// <summary>
    /// 构造 <c>DeployRotaterScRsp</c> 响应包并写入协议数据。
    /// </summary>
    public PacketDeployRotaterScRsp(RotaterData rotaterData, int curNum, int maxNum) : base(CmdIds.DeployRotaterScRsp)
    {
        var proto = new DeployRotaterScRsp
        {
            EnergyInfo = new RotaterEnergyInfo
            {
                MaxNum = (uint)maxNum,
                CurNum = (uint)curNum
            },
            RotaterData = rotaterData
        };

        SetData(proto);
    }
}