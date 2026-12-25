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
    BattleSynergies synergies,
    FoeReaches reaches,
    UnitEffects effects,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    public BattlePolarity Polarity { get; private set; } = BattlePolarity.Solar;

    public int Conduit { get; private set; } = relics.StartingConduit;

    /// <summary>Whether polarity is active for the player: the player holds Conduit or fields an Eclipse unit.</summary>
    public bool IsActive => Conduit > 0 || HasEclipsePlayerUnit();

    public void AddConduit(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Conduit += amount;
    }

    /// <summary>
    /// Turns the polarity. The player gains <paramref name="bonusConduit"/> and their relics' and Eclipse synergy's
    /// Conduit; then each side's Eclipse synergy shields its units as the tide turns Umbral, or burns the foes it
    /// reaches as it turns Solar: the player's in the name of <paramref name="commanderId"/>, the enemy's in its
    /// leader's.
    /// </summary>
    public void Shift(int bonusConduit, UnitId commanderId)
    {
        AddConduit(bonusConduit + relics.ConduitOnPolarityShift + synergies.For(Faction.Player).EclipseShiftConduit);
        Polarity = Polarity switch
        {
            BattlePolarity.Solar => BattlePolarity.Umbral,
            BattlePolarity.Umbral => BattlePolarity.Solar,
            _ => throw new InvalidOperationException($"The battle's polarity {Polarity} is neither Solar nor Umbral."),
        };

        TurnTide(Faction.Player, commanderId);
        TurnTide(Faction.Enemy, roster.EnemyLeader()?.Id);
        bus.Publish(new PolarityShiftedEvent(timeline.CurrentTick, Polarity, Conduit));
    }

    private void TurnTide(Faction side, UnitId? sourceId)
    {
        TraitSynergies eclipse = synergies.For(side);
        if (Polarity == BattlePolarity.Umbral)
        {
            foreach (Unit ally in roster.GetAlive(side))
            {
                effects.GrantShield(sourceId, ally.Id, eclipse.EclipseUmbralShield);
            }

            return;
        }

        if (eclipse.EclipseSolarBurn <= 0)
        {
            return;
        }

        foreach (Unit foe in reaches.Of(side, eclipse.SolarBurnReach))
        {
            effects.ApplyStatus(sourceId, foe.Id, StatusType.PlasmaBurn, eclipse.EclipseSolarBurn);
        }
    }

    private bool HasEclipsePlayerUnit()
    {
        IReadOnlyList<ActiveTraitSynergy> active = synergies.For(Faction.Player).Active;
        for (int i = 0; i < active.Count; i++)
        {
            if (active[i].Trait == UnitTrait.Eclipse && active[i].UniqueUnitCount > 0)
            {
                return true;
            }
        }

        IReadOnlyList<Unit> allies = roster.GetAlive(Faction.Player);
        for (int i = 0; i < allies.Count; i++)
        {
            if (allies[i].Definition.Profile.HasTrait(UnitTrait.Eclipse))
            {
                return true;
            }
        }

        return false;
    }
}
