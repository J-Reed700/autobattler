using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// The trait synergies the player's living units form, as last counted. The battle recounts them as it is set up and
/// whenever a player unit arrives or its death is handled, not on every read: a player unit dealt a fatal hit still
/// counts until its death is handled, after any thorns and execute that hit sets off.
/// </summary>
internal sealed class PlayerSynergies(BattleRoster roster)
{
    public IReadOnlyList<ActiveTraitSynergy> Active { get; private set; } = [];

    public void Recount() => Active = TraitSynergyService.ComputeActiveTraits(roster.GetAlive(Faction.Player));
}
