using EggLink.DanhengServer.Command;

namespace EggLink.DanhengServer.WebServer.Server;

public class MuipCommandSender(MuipSession session, Action<string> action) : ICommandSender
{
    public MuipSession Session { get; } = session;
    public Action<string> MsgAction { get; } = action;
    public int SenderUid { get; set; } = session.Account?.Uid ?? 0;

    /// <summary>
    /// 判断是否包含 <c>Permission</c>。
    /// </summary>
    public bool HasPermission(string permission)
    {
        if (Session.IsAdmin) return true;

        return Session.Account?.Permissions?.Contains(permission) ?? false;
    }

    /// <summary>
    /// 发送 <c>Msg</c>。
    /// </summary>
    public async ValueTask SendMsg(string msg)
    {
        MsgAction(msg);
        await Task.CompletedTask;
    }

    /// <summary>
    /// 获取 <c>Sender</c>。
    /// </summary>
    public int GetSender()
    {
        return SenderUid;
    }
}