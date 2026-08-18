using EggLink.DanhengServer.Enums.Rogue;
using EggLink.DanhengServer.GameServer.Game.Battle;

namespace EggLink.DanhengServer.GameServer.Game.ChessRogue.Modifier.ModifierEffect.Effects;

[ModifierEffect(ModifierEffectTypeEnum.SetColCanMove)]
public class ModifierEffectSetColCanMove : ModifierEffectHandler
{
    /// <summary>
    /// 处理 <c>Confirmed</c> 事件。
    /// </summary>
    public override async ValueTask OnConfirmed(ChessRogueDiceModifierInstance modifierInstance,
        ChessRogueInstance chessRogueInstance)
    {
        var curCol = chessRogueInstance.CurCell?.PosX ?? 0;

        var col = modifierInstance.EffectConfig.Params.GetValueOrDefault("Col", "0").Split(";");
        foreach (var c in col)
            if (c.StartsWith("~")) // ~1 means cur + 1
            {
                var offset = int.Parse(c[1..]);
                foreach (var cell in chessRogueInstance.RogueCells.Values.Where(cell =>
                             cell.PosX == curCol + offset && !cell.IsCollapsed()))
                    chessRogueInstance.CanMoveCellIdList.Add(cell.CellId);
            }
            else
            {
                foreach (var cell in chessRogueInstance.RogueCells.Values.Where(cell =>
                             cell.PosX == int.Parse(c) && !cell.IsCollapsed()))
                    chessRogueInstance.CanMoveCellIdList.Add(cell.CellId);
            }

        await ValueTask.CompletedTask;
    }

    /// <summary>
    /// 选择 <c>ModifierCell</c>。
    /// </summary>
    public override async ValueTask SelectModifierCell(ChessRogueDiceModifierInstance modifierInstance,
        ChessRogueInstance chessRogueInstance,
        int selectCellId)
    {
        await ValueTask.CompletedTask;
    }

    /// <summary>
    /// 选择 <c>Cell</c>。
    /// </summary>
    public override async ValueTask SelectCell(ChessRogueDiceModifierInstance modifierInstance,
        ChessRogueInstance chessRogueInstance,
        int selectCellId)
    {
        await ValueTask.CompletedTask;
    }

    /// <summary>
    /// 在 <c>Battle</c> 前执行准备处理。
    /// </summary>
    public override void BeforeBattle(ChessRogueDiceModifierInstance modifierInstance, BattleInstance battle,
        ChessRogueInstance instance)
    {
    }

    /// <summary>
    /// 在 <c>Battle</c> 后执行收尾处理。
    /// </summary>
    public override async ValueTask AfterBattle(ChessRogueDiceModifierInstance modifierInstance, BattleInstance battle)
    {
        await ValueTask.CompletedTask;
    }
}