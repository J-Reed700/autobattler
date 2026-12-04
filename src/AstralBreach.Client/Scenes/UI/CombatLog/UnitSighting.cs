using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>A unit the log has seen, by the name and side its lines give it.</summary>
internal readonly record struct UnitSighting(UnitId Id, string Name, Faction Faction);
