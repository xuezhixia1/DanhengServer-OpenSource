namespace EggLink.DanhengServer.GameServer.Game.Scene.Component;

public interface IGameModifier
{
    public List<string> Modifiers { get; set; }
    /// <summary>
    /// 添加 <c>Modifier</c>。
    /// </summary>
    public ValueTask AddModifier(string modifierName);
    /// <summary>
    /// 移除 <c>Modifier</c>。
    /// </summary>
    public ValueTask RemoveModifier(string modifierName);
}