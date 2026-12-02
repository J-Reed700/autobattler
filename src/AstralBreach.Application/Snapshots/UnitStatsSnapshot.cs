namespace AstralBreach.Application.Snapshots;

/// <summary>A unit's current stat line.</summary>
public sealed record UnitStatsSnapshot(
    int MaxHp,
    int MaxMana,
    int Attack,
    int Flux,
    int Armor,
    int ThornsDamage,
    UnitStrikeSnapshot Strike);
