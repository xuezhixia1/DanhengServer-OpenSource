namespace EggLink.DanhengServer.GameServer.Server.Packet;

public abstract class Handler
{
    /// <summary>
    /// 执行当前处理器的核心处理流程。
    /// </summary>
    public abstract Task OnHandle(Connection connection, byte[] header, byte[] data);
}