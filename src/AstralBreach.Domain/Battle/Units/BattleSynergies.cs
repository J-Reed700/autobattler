using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// The trait synergies each side's living units form, as last counted. The battle recounts a side's as one of its
/// units arrives and whenever one's death is handled, not on every read: a unit dealt a fatal hit still counts until
/// its death is handled, after any thorns and execute that hit sets off.
/// </summary>
internal sealed class BattleSynergies(BattleRoster roster)
{
    private TraitSynergies _player = TraitSynergies.Of(Faction.Player, []);
    private TraitSynergies _enemy = TraitSynergies.Of(Faction.Enemy, []);

    /// <summary>The synergies of <paramref name="side"/>, which only that side's units are given bonuses from.</summary>
    public TraitSynergies For(Faction side) => side switch
    {
        Faction.Player => _player,
        Faction.Enemy => _enemy,
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, "A unit fights for the player or the enemy."),
    };

    public void Recount(Faction side)
    {
        TraitSynergies counted = TraitSynergies.Count(side, roster.GetAlive(side));
        switch (side)
        {
            case Faction.Player:
                _player = counted;
                break;
            case Faction.Enemy:
                _enemy = counted;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(side), side, "A unit fights for the player or the enemy.");
        }
    }
}
