namespace AstralBreach.Client.Scenes.UI.Battle.Telemetry;

/// <summary>One formatted unit row in the Astral Recount bar chart.</summary>
/// <param name="UnitName">The unit's display name.</param>
/// <param name="AwardBadge">Optional tactical award tag (MVP, ENABLER, IRON WALL, FINISHER).</param>
/// <param name="PrimaryShare">Primary bar width fraction relative to the top row in this metric (0..1).</param>
/// <param name="SecondaryShare">Stacked secondary bar fraction (Overkill, Overheal, or Causal boost; 0..1).</param>
/// <param name="ValueCaption">Right-aligned numeric summary for the active metric.</param>
/// <param name="DetailTooltip">Complete causal breakdown shown when hovering the row.</param>
internal sealed record RecountRowModel(
    string UnitName,
    string? AwardBadge,
    float PrimaryShare,
    float SecondaryShare,
    string ValueCaption,
    string DetailTooltip);
