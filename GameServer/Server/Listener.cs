using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.GameServer.Server;

public class Listener : DanhengListener
{
    /// <summary>
    /// 获取 <c>ActiveConnection</c>。
    /// </summary>
    public static Connection? GetActiveConnection(int uid)
    {
        var con = Connections.Values.FirstOrDefault(c =>
            (c as Connection)?.Player?.Uid == uid && c.State == SessionStateEnum.ACTIVE) as Connection;
        return con;
    }
}