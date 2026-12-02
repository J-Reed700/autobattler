using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Where a trigger lives in a battle, which decides its owner: a relic's trigger has none and acts for the
/// player, an innate trigger belongs to a unit of its kind, an item's trigger to the commander who carries the
/// item, a doctrine's trigger to the enemy that bears it, and any other augment to the ally it is attached to.
/// </summary>
internal sealed record TriggerHome(RelicDefId? Relic, UnitDefId? InnateOf, bool OnCommander, Faction Faction);
