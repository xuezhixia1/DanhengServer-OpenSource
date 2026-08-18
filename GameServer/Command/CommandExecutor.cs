using EggLink.DanhengServer.Command;

namespace EggLink.DanhengServer.GameServer.Command;

public static class CommandExecutor
{
    public delegate void RunCommand(ICommandSender sender, string cmd);

    public static event RunCommand? OnRunCommand;

    /// <summary>
    /// 执行 <c>Command</c>。
    /// </summary>
    public static void ExecuteCommand(ICommandSender sender, string cmd)
    {
        OnRunCommand?.Invoke(sender, cmd);
    }
}