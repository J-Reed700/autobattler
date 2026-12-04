using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// The Swarm synergy's summons: a unit that falls leaves its side's summon near where it fell, up to its side's cap
/// each pulse. The content states which unit each side's summon is. A summon that falls leaves none. Content
/// validation makes sure each side has exactly one, so a catalog without one is a fault, and summoning throws.
/// </summary>
internal sealed class SwarmSummons(BattleSynergies synergies, UnitSummons summons, UnitCatalog units) : IPulseAllowance
{
    private readonly Dictionary<Faction, int> _summonedThisPulse = [];

    public void BeginPulse() => _summonedThisPulse.Clear();

    /// <summary>A summon that finds no open hex is lost but still counts toward its side's cap.</summary>
    /// <exception cref="InvalidOperationException">The battle's catalog has no summon for the side.</exception>
    public void OnUnitDied(Unit fallen, HexCoord where)
    {
        TraitSynergies swarm = synergies.For(fallen.Faction);
        _summonedThisPulse.TryGetValue(fallen.Faction, out int summoned);
        if (summoned >= swarm.SwarmDeathSummonsPerPulse)
        {
            return;
        }

        UnitDefId summon = units.SwarmSummonOf(fallen.Faction).Id;
        if (fallen.Definition.Id == summon)
        {
            return;
        }

        _summonedThisPulse[fallen.Faction] = summoned + 1;
        summons.SummonNear(summon, fallen.Faction, where);
    }
}
