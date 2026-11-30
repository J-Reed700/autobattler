using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>How the run is set up: its id and seed, the battle mode it plays, and its Breach Depth.</summary>
public sealed record RunSettingsSnapshot(string RunId, ulong Seed, BattleModeKind Mode, int BreachDepth);
