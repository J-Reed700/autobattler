using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// The Swarm synergy's bone drones: a player unit that falls leaves a drone near where it fell, up to the synergy's
/// cap each pulse. A drone that falls leaves none.
/// </summary>
internal sealed class SwarmDrones(UnitCatalog units, PlayerSynergies synergies, UnitSummons summons) : IPulseAllowance
{
    /// <summary>
    /// The engine names this one unit of the content. Content without it has no drones: the Swarm synergy still
    /// counts, and its deaths summon nothing.
    /// </summary>
    private static readonly UnitDefId BoneDroneId = new("bone_drone");

    private int _summonedThisPulse;

    public void BeginPulse() => _summonedThisPulse = 0;

    /// <summary>A drone that finds no open hex is lost but still counts toward the cap.</summary>
    public void OnPlayerUnitDied(Unit fallen, HexCoord where)
    {
        if (fallen.Definition.Id == BoneDroneId)
        {
            return;
        }

        if (_summonedThisPulse < TraitSynergyService.GetSwarmDeathDroneCapPerPulse(synergies.Active) && units.Contains(BoneDroneId))
        {
            _summonedThisPulse++;
            summons.SummonNear(BoneDroneId, Faction.Player, where);
        }
    }
}
