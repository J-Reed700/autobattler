using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Commands;

/// <summary>The command dock's two buttons: whether each can be pressed and what it says.</summary>
/// <param name="ClashDisabled">Whether START CLASH is greyed out: it is pressed only when the battle would start a clash.</param>
/// <param name="ClashText">The clash button's text: a blitz runs its clash live.</param>
/// <param name="StepDisabled">Whether the commander can't step this phase.</param>
/// <param name="StepText">The step button's text, which asks for a hex while the step is aimed.</param>
/// <param name="StepActive">Whether the step is aimed, which lights the step button.</param>
internal sealed record CommandBarModel(bool ClashDisabled, string ClashText, bool StepDisabled, string StepText, bool StepActive)
{
    /// <summary>The buttons for <paramref name="battle"/>, with the commander's step aimed or not.</summary>
    public static CommandBarModel For(BattleSnapshot battle, bool commanderStepMode) =>
        new(
            !battle.Flow.Pulse.CanStart,
            battle.Flow.Mode == BattleModeKind.RealtimeBlitz ? "BLITZ LIVE" : "START CLASH",
            !battle.Commander.StepAvailable,
            commanderStepMode ? "PICK ADJACENT HEX" : "STEP COMMANDER (M)",
            commanderStepMode);
}
