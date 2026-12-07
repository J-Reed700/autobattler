using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The units a node's encounter fields; empty, with no boss, for a node without one.</summary>
/// <param name="BossName">The boss's name, if the squad has a boss.</param>
/// <param name="BossUnitId">The boss, if the squad has one.</param>
/// <param name="FeaturedUnitId">The flagship unit that displays the node's escalated visual stage (the boss, or an elite's doctrine bearer).</param>
/// <param name="Units">Each unit the encounter spawns, once, in the order it first spawns.</param>
internal sealed record SquadPreview(string? BossName, UnitDefId? BossUnitId, UnitDefId? FeaturedUnitId, IReadOnlyList<UnitDefId> Units);
