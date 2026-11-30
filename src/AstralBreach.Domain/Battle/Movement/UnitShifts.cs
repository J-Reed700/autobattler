using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Movement;

/// <summary>
/// Reports a unit shifted by an ability or an effect rather than by its own move, and gives a player unit the Kinetic
/// synergy's shield and attack for it, a few times each pulse.
/// </summary>
internal sealed class UnitShifts(
    BattleRoster roster,
    PlayerSynergies synergies,
    UnitEffects effects,
    BattleTimeline timeline,
    IDomainEventBus bus) : IPulseAllowance
{
    public const int MaxBuffsPerUnitPerPulse = 4;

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
        if (unit is null || unit.Faction != Faction.Player)
        {
            return;
        }

        int shield = TraitSynergyService.GetKineticShiftShield(synergies.Active);
        int attack = TraitSynergyService.GetKineticShiftAttack(synergies.Active);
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
