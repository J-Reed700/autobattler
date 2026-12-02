using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Triggers;

/// <summary>
/// Puts a trigger into play: from then on it listens to the battle's events and runs its effects, for the unit
/// <c>ownerId</c> or, with no owner, for the side alone (a relic's).
/// </summary>
internal interface IBattleTriggers
{
    void Register(TriggerDefinition trigger, UnitId? ownerId, Faction ownerFaction);
}
