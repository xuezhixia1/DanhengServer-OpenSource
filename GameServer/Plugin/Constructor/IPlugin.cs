namespace EggLink.DanhengServer.GameServer.Plugin.Constructor;

public interface IPlugin
{
    /// <summary>
    /// 处理 <c>Load</c> 事件。
    /// </summary>
    public void OnLoad();
    /// <summary>
    /// 处理 <c>Unload</c> 事件。
    /// </summary>
    public void OnUnload();
}