using EggLink.DanhengServer.Internationalization;
using EggLink.DanhengServer.Kcp;

namespace EggLink.DanhengServer.Command.Command.Cmd;

[CommandInfo("windy", "Kinda windy today!", "/windy <lua>")]
public class CommandWindy : ICommand
{
    /// <summary>
    /// 读取指定 Lua 字节码并作为握手包发送给目标玩家。
    /// </summary>
    [CommandDefault]
    public async ValueTask Windy(CommandArg arg)
    {
        if (arg.Target == null)
        {
            await arg.SendMsg(I18NManager.Translate("Game.Command.Notice.PlayerNotFound"));
            return;
        }

        var filePath = Path.Combine(Environment.CurrentDirectory, "Lua", arg.Raw);
        if (File.Exists(filePath))
        {
            var fileBytes = await File.ReadAllBytesAsync(filePath);
            await arg.Target.SendPacket(new HandshakePacket(fileBytes));
            await arg.SendMsg("Read BYTECODE from Lua script: " + filePath.Replace("\\", "/"));
        }
        else
        {
            await arg.SendMsg("Error reading Lua script: " + arg.Raw.Replace("\\", "/"));
        }
    }
}