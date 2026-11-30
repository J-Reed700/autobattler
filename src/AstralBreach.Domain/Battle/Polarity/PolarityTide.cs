using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Polarity;

/// <summary>
/// The battle's polarity, Solar or Umbral, which turns at the start of every pulse after the first, and the Conduit
/// the player gathers as it turns.
/// </summary>
internal sealed class PolarityTide(
    RelicPassives relics,
    BattleRoster roster,
    PlayerSynergies synergies,
    UnitEffects effects,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    public BattlePolarity Polarity { get; private set; } = BattlePolarity.Solar;

    public int Conduit { get; private set; } = relics.StartingConduit;

    public void AddConduit(int amount)
    {
        if (amount > 0)
        {
            Conduit += amount;
        }
    }

    /// <summary>
    /// Turns the polarity. The player gains <paramref name="bonusConduit"/> and their relics' and Eclipse synergy's
    /// Conduit; then the Eclipse synergy shields the player's units as the tide turns Umbral, or burns the enemy's as
    /// it turns Solar, in the name of <paramref name="commanderId"/>.
    /// </summary>
    public void Shift(int bonusConduit, UnitId commanderId)
    {
        AddConduit(Math.Max(0, bonusConduit) + relics.ConduitOnPolarityShift + TraitSynergyService.GetEclipseShiftConduit(synergies.Active));
        switch (Polarity)
        {
            case BattlePolarity.Solar:
                Polarity = BattlePolarity.Umbral;
                ShieldAllies(commanderId);
                break;
            case BattlePolarity.Umbral:
                Polarity = BattlePolarity.Solar;
                BurnEnemies(commanderId);
                break;
            default:
                throw new InvalidOperationException($"The battle's polarity {Polarity} is neither Solar nor Umbral.");
        }

        bus.Publish(new PolarityShiftedEvent(timeline.CurrentTick, Polarity, Conduit));
    }

    private void ShieldAllies(UnitId commanderId)
    {
        int shield = TraitSynergyService.GetEclipseTier2UmbralShield(synergies.Active);
        foreach (Unit ally in roster.GetAlive(Faction.Player).OrderBy(unit => unit.Id))
        {
            effects.GrantShield(commanderId, ally.Id, shield);
        }
    }

    private void BurnEnemies(UnitId commanderId)
    {
        int burn = TraitSynergyService.GetEclipseTier2SolarBurn(synergies.Active);
        foreach (Unit enemy in roster.GetAlive(Faction.Enemy).OrderBy(unit => unit.Id))
        {
            effects.ApplyStatus(commanderId, enemy.Id, StatusType.PlasmaBurn, burn);
        }
    }
}
