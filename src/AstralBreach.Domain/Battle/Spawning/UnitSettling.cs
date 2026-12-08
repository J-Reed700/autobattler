using AstralBreach.Domain.Battle.Deployment;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// Settles a newly placed unit on its side: a player unit may be repositioned, an enemy takes the sector's starting
/// shield, and either joins its side's synergy count.
/// </summary>
internal sealed class UnitSettling(SectorSpawnScaling scaling, Repositioning repositioning, BattleSynergies synergies)
{
    public void Settle(Unit unit)
    {
        switch (unit.Faction)
        {
            case Faction.Player:
                repositioning.Track(unit);
                break;
            case Faction.Enemy:
                unit.AddShield(scaling.EnemyStartingShield(unit));
                break;
            default:
                throw new InvalidOperationException($"Unit {unit.Id.Value} fights for {unit.Faction}, neither the player nor the enemy.");
        }

        synergies.Recount(unit.Faction);
    }
}
