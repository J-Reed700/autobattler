using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>
/// A boss cue to play as a taunt: its entrance taunt when <see cref="PhaseNumber"/> is null, or its phase-shift bark
/// when shifting into that phase, with its portrait at <see cref="PortraitStage"/>.
/// </summary>
internal sealed record BossArrival(UnitDefId DefId, string Name, PromotionStage PortraitStage, int? PhaseNumber = null)
{
    /// <summary>
    /// The stage a boss's portrait shows in <paramref name="encounter"/>: the stage the boss fight features its boss at,
    /// which holds after the boss has fallen.
    /// </summary>
    /// <exception cref="InvalidOperationException">The encounter is no boss fight, the only kind that fields a boss.</exception>
    public static PromotionStage PortraitStageIn(EncounterSnapshot encounter)
    {
        ArgumentNullException.ThrowIfNull(encounter);
        return encounter is { BossFight: not null, Featured: { } boss }
            ? boss.Stage
            : throw new InvalidOperationException($"{encounter.Name} fields a boss but features none; content keeps bosses to boss fights.");
    }
}
