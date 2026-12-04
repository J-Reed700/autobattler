namespace AstralBreach.Application.Snapshots;

/// <summary>How far and how fast a unit strikes: its attack range in hexes and its haste.</summary>
public sealed record UnitStrikeSnapshot(
    int Range,
    double Haste);
