using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>
/// A boss cue to play as a taunt: its entrance taunt when <see cref="PhaseNumber"/> is null, or its phase-shift bark
/// when shifting into that phase, showing the boss's <see cref="VisualStage"/> portrait.
/// </summary>
internal sealed record BossArrival(UnitDefId DefId, string Name, PromotionStage VisualStage, int? PhaseNumber = null);
