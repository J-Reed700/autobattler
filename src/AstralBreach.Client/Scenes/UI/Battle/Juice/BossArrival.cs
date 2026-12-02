using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>A boss that arrived with an enemy wave: its unit and its name, for its entrance taunt.</summary>
internal sealed record BossArrival(UnitDefId DefId, string Name);
