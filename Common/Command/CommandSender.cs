using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.Command;

public interface ICommandSender
{
    /// <summary>
    /// 发送 <c>Msg</c>。
    /// </summary>
    public ValueTask SendMsg(string msg);

    /// <summary>
    /// 判断是否包含 <c>Permission</c>。
    /// </summary>
    public bool HasPermission(string permission);

    /// <summary>
    /// 获取 <c>Sender</c>。
    /// </summary>
    public int GetSender();
}

public class ConsoleCommandSender(Logger logger) : ICommandSender
{
    /// <summary>
    /// 发送 <c>Msg</c>。
    /// </summary>
    public async ValueTask SendMsg(string msg)
    {
        logger.Info(msg);
        await Task.CompletedTask;
    }

    /// <summary>
    /// 判断是否包含 <c>Permission</c>。
    /// </summary>
    public bool HasPermission(string permission)
    {
        return true;
    }

    /// <summary>
    /// 获取 <c>Sender</c>。
    /// </summary>
    public int GetSender()
    {
        return 0;
    }
}