namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>The act readiness strip's readouts.</summary>
/// <param name="Hull">The commander's hull with what the transition restored, e.g. "62/88  (+20 REPAIRED)".</param>
/// <param name="HullTone">The hull readout's color, which turns once the hull is low.</param>
/// <param name="Salvage">The run's Salvage with what the transition awarded, e.g. "140  (+60)".</param>
/// <param name="Deck">The deck's size, e.g. "14 CARDS".</param>
/// <param name="Depth">The run's breach depth and its title, e.g. "D2 · FRACTURED".</param>
/// <param name="AwakenedBounty">What an awakened boss's bounty paid: the relic's name, or the Salvage paid in its place; null when the boss was not awakened.</param>
internal sealed record TransitionReadinessModel(
    string Hull,
    TransitionTone HullTone,
    string Salvage,
    string Deck,
    string Depth,
    string? AwakenedBounty);
