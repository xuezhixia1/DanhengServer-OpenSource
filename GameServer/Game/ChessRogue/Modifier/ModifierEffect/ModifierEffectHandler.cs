using EggLink.DanhengServer.GameServer.Game.Battle;

namespace EggLink.DanhengServer.GameServer.Game.ChessRogue.Modifier.ModifierEffect;

public abstract class ModifierEffectHandler
{
    /// <summary>
    /// 处理 <c>Confirmed</c> 事件。
    /// </summary>
    public abstract ValueTask OnConfirmed(ChessRogueDiceModifierInstance modifierInstance,
        ChessRogueInstance chessRogueInstance);

    /// <summary>
    /// 选择 <c>ModifierCell</c>。
    /// </summary>
    public abstract ValueTask SelectModifierCell(ChessRogueDiceModifierInstance modifierInstance,
        ChessRogueInstance chessRogueInstance, int selectCellId);

    /// <summary>
    /// 选择 <c>Cell</c>。
    /// </summary>
    public abstract ValueTask SelectCell(ChessRogueDiceModifierInstance modifierInstance,
        ChessRogueInstance chessRogueInstance, int selectCellId);

    /// <summary>
    /// 在 <c>Battle</c> 前执行准备处理。
    /// </summary>
    public abstract void BeforeBattle(ChessRogueDiceModifierInstance modifierInstance, BattleInstance battle,
        ChessRogueInstance instance);

    /// <summary>
    /// 在 <c>Battle</c> 后执行收尾处理。
    /// </summary>
    public abstract ValueTask AfterBattle(ChessRogueDiceModifierInstance modifierInstance, BattleInstance battle);
}