namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The stats a unit's tier gives it: its definition's, with each promotion's bonuses, before gear, sector scaling and
/// anything the battle changes. A stat above its baseline has been raised.
/// </summary>
public sealed record UnitTierBaselineSnapshot(
    int Attack,
    int Flux,
    int Armor,
    int Range,
    double Haste);
