using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.Scene;

public class PacketUpdateFloorSavedValueNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>UpdateFloorSavedValueNotify</c> 协议包并写入数据。
    /// </summary>
    public PacketUpdateFloorSavedValueNotify(string name, int savedValue, PlayerInstance player) : base(
        CmdIds.UpdateFloorSavedValueNotify)
    {
        var proto = new UpdateFloorSavedValueNotify
        {
            FloorId = (uint)player.SceneInstance!.FloorId,
            PlaneId = (uint)player.SceneInstance!.PlaneId
        };

        proto.SavedValue.Add(name, savedValue);

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>UpdateFloorSavedValueNotify</c> 协议包并写入数据。
    /// </summary>
    public PacketUpdateFloorSavedValueNotify(Dictionary<string, int> update, PlayerInstance player) : base(
        CmdIds.UpdateFloorSavedValueNotify)
    {
        var proto = new UpdateFloorSavedValueNotify
        {
            FloorId = (uint)player.SceneInstance!.FloorId,
            PlaneId = (uint)player.SceneInstance!.PlaneId
        };

        foreach (var i in update) proto.SavedValue.Add(i.Key, i.Value);

        SetData(proto);
    }
}