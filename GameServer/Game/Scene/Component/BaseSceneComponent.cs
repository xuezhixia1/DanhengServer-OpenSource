namespace EggLink.DanhengServer.GameServer.Game.Scene.Component;

public abstract class BaseSceneComponent(SceneInstance scene)
{
    public SceneInstance SceneInst { get; } = scene;
    /// <summary>
    /// 初始化 <c>ialize</c>。
    /// </summary>
    public abstract ValueTask Initialize();
}