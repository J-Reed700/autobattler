using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Movement;

/// <summary>
/// Reports a unit shifted on the board (a normal step, dash, swap, pull, or knockback), and gives the unit its own
/// side's Kinetic synergy shield and attack for it, up to <see cref="MaxBuffsPerUnitPerPulse"/> times each pulse.
/// </summary>
internal sealed class UnitShifts(
    BattleRoster roster,
    BattleSynergies synergies,
    UnitEffects effects,
    BattleTimeline timeline,
    IDomainEventBus bus) : IPulseAllowance
{
    public const int MaxBuffsPerUnitPerPulse = 3;

    private readonly Dictionary<UnitId, int> _buffsThisPulse = [];

    public void BeginPulse() => _buffsThisPulse.Clear();

    /// <summary>Reports a shift from <paramref name="from"/> to <paramref name="to"/>; a unit that ends where it began has not shifted.</summary>
    public void Notify(UnitId unitId, HexCoord from, HexCoord to, bool wasForced)
    {
        if (from == to)
        {
            return;
        }

        bus.Publish(new UnitShiftedEvent(timeline.CurrentTick, unitId, from, to, wasForced));
        GrantKineticBonus(unitId);
    }

    private void GrantKineticBonus(UnitId unitId)
    {
        Unit? unit = roster.FindLiving(unitId);
        if (unit is null)
        {
            return;
        }

        TraitSynergies kinetic = synergies.For(unit.Faction);
        int shield = kinetic.KineticShiftShield;
        int attack = kinetic.KineticShiftAttack;
        if (shield <= 0 && attack <= 0)
        {
            return;
        }

        _buffsThisPulse.TryGetValue(unitId, out int count);
        if (count >= MaxBuffsPerUnitPerPulse)
        {
            return;
        }

        _buffsThisPulse[unitId] = count + 1;
        effects.GrantShield(unit.Id, unit.Id, shield);
        if (attack > 0)
        {
            effects.BuffStats(unit.Id, new StatModifier { Attack = attack });
        }
    }
}
