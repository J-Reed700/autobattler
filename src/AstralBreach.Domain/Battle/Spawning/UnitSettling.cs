using AstralBreach.Domain.Battle.Deployment;
using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// Settles a newly placed unit on its side: registers it with battle telemetry, tracks repositioning for player units,
/// applies the sector's starting shield for enemies as an unattributed ambient shield, and recounts synergies.
/// </summary>
internal sealed class UnitSettling(
    SectorSpawnScaling scaling,
    Repositioning repositioning,
    BattleSynergies synergies,
    BattleTelemetryLedger telemetry)
{
    public void Settle(Unit unit)
    {
        telemetry.RegisterUnit(unit);
        switch (unit.Faction)
        {
            case Faction.Player:
                repositioning.Track(unit);
                break;
            case Faction.Enemy:
                int added = unit.AddShield(scaling.EnemyStartingShield(unit));
                telemetry.RecordStartingShield(unit, added);
                break;
            default:
                throw new InvalidOperationException($"Unit {unit.Id.Value} fights for {unit.Faction}, neither the player nor the enemy.");
        }

        synergies.Recount(unit.Faction);
    }
}
