using EggLink.DanhengServer.Enums.Fight;
using EggLink.DanhengServer.GameServer.Game.MultiPlayer.MarbleGame;
using EggLink.DanhengServer.GameServer.Game.MultiPlayer.MarbleGame.Sync;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Fight;

public class PacketFightGeneralScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>FightGeneralScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketFightGeneralScNotify(MarbleNetWorkMsgEnum msgType, MarbleNetWorkMsgEnum syncType,
        MarbleGameRoomInstance game) : base(CmdIds.FightGeneralScNotify)
    {
        var proto = new FightGeneralScNotify
        {
            NetworkMsgType = (uint)msgType,
            FightGeneralInfo = new FightGeneralServerInfo
            {
                FightGameInfo =
                {
                    new FightGameInfo
                    {
                        MarbleGameInfo = game.ToProto(),
                        GameMessageType = (uint)syncType
                    }
                }
            }
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>FightGeneralScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketFightGeneralScNotify(MarbleNetWorkMsgEnum msgType, MarbleNetWorkMsgEnum syncType,
        FightMarbleSealInfo sealInfo) : base(CmdIds.FightGeneralScNotify)
    {
        var proto = new FightGeneralScNotify
        {
            NetworkMsgType = (uint)msgType,
            FightGeneralInfo = new FightGeneralServerInfo
            {
                FightGameInfo =
                {
                    new FightGameInfo
                    {
                        FightMarbleSealInfo = sealInfo,
                        GameMessageType = (uint)syncType
                    }
                }
            }
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>FightGeneralScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketFightGeneralScNotify(MarbleNetWorkMsgEnum msgType, List<MarbleGameBaseSyncData> sync) : base(
        CmdIds.FightGeneralScNotify)
    {
        var proto = new FightGeneralScNotify
        {
            NetworkMsgType = (uint)msgType,
            FightGeneralInfo = new FightGeneralServerInfo
            {
                FightGameInfo = { sync.Select(x => x.ToProto()) }
            }
        };

        SetData(proto);
    }
}