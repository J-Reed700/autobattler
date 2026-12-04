using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using static System.FormattableString;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Raises the event a trigger waits for, through the operation that raises it in a battle wherever one exists:
/// a real death, hit, commander wound, shield, promotion, shift, deployment, pulse or polarity shift. Casts, attacks and attachments
/// are published as the tick service and the battle publish them, without running what comes with them.
/// The event's actor matches the trigger's filter: the owner for an owner-only trigger, another ally for an
/// allied-only one, and an enemy of the owner otherwise.
/// </summary>
internal static class TriggerEvents
{
    private const int ProbeShield = 5;
    private const int ProbeDamage = 7;
    private static readonly AbilityDefId ProbeAbility = new("zz_fx_probe_ability");
    private static readonly AugmentDefId ProbeAugment = new("zz_fx_probe_augment");

    public static void Raise(ArenaRoster arena, TriggerShape trigger, Unit? owner, Faction ownerFaction, PlayNotes notes)
    {
        HarnessFaultException.ThrowIfNull(arena);
        HarnessFaultException.ThrowIfNull(trigger);
        HarnessFaultException.ThrowIfNull(notes);
        BattleAggregate battle = arena.Battle;
        switch (trigger.Event)
        {
            case TriggerEvent.None:
                notes.Add("waits for no event");
                return;
            case TriggerEvent.PulseStarted:
                battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
                notes.Add(Invariant($"{trigger.Event}"));
                return;
            case TriggerEvent.PulseEnded:
                battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
                battle.EndClashPulse();
                notes.Add(Invariant($"{trigger.Event}"));
                return;
            case TriggerEvent.PolarityShifted:
                battle.ShiftPolarity(0);
                battle.EventBus.Flush();
                notes.Add(Invariant($"{trigger.Event}"));
                return;
            case TriggerEvent.CommanderDamaged:
                // Whoever the trigger's filter names, the event is the player's commander losing health.
                battle.DealDamage(null, battle.PlayerCommanderId, ProbeDamage, DamageType.Kinetic, DamageOrigin.Attack);
                battle.EventBus.Flush();
                notes.Add(Invariant($"{trigger.Event}"));
                return;
        }

        if (PickActor(battle, trigger.Filter, owner, ownerFaction) is not Unit actor)
        {
            notes.Add(Invariant($"{trigger.Event} without an actor"));
            return;
        }

        RaiseBy(arena, trigger.Event, actor, notes);
        battle.EventBus.Flush();
    }

    private static Unit? PickActor(BattleAggregate battle, TriggerFilter filter, Unit? owner, Faction ownerFaction)
    {
        if (filter == TriggerFilter.Owner)
        {
            return owner is { IsAlive: true } ? owner : null;
        }

        Faction side = filter == TriggerFilter.Allies ? ownerFaction : Opposing(ownerFaction);
        return battle.GetAliveUnits(side)
            .Where(u => !u.IsCommander && u.Id != owner?.Id)
            .OrderBy(u => u.CurrentHp + u.Shield)
            .ThenBy(u => u.Id)
            .FirstOrDefault();
    }

    private static void RaiseBy(ArenaRoster arena, TriggerEvent kind, Unit actor, PlayNotes notes)
    {
        BattleAggregate battle = arena.Battle;
        string outcome = "";
        switch (kind)
        {
            case TriggerEvent.UnitDied:
                ArenaPlacement.Kill(battle, actor);
                break;
            case TriggerEvent.DamageDealt:
                battle.DealDamage(null, actor.Id, ProbeDamage, DamageType.Kinetic, DamageOrigin.Attack);
                break;
            case TriggerEvent.ShieldGained:
                battle.GrantShield(null, actor.Id, ProbeShield);
                break;
            case TriggerEvent.UnitPromoted:
                outcome = battle.TryPromoteUnit(actor.Id) ? "" : " refused";
                break;
            case TriggerEvent.UnitShifted:
                outcome = TryShift(arena, actor) ? "" : " without room";
                break;
            case TriggerEvent.UnitDeployed:
                outcome = battle.TrySummonUnitNear(ArenaUnits.Frail, actor.Faction, arena.PositionOf(actor)) is null
                    ? " without room"
                    : "";
                break;
            default:
                outcome = TryPublish(battle, kind, actor) ? "" : " without a target";
                break;
        }

        notes.Add(Invariant($"{kind}{outcome} by {actor.Id.Value}"));
    }

    // Casts, attacks and attachments come with effects of their own; only their events are published here. An
    // attack needs an enemy to hit, so a side with none to face raises none.
    private static bool TryPublish(BattleAggregate battle, TriggerEvent kind, Unit actor)
    {
        Unit? target = battle.GetAliveUnits(Opposing(actor.Faction)).OrderBy(u => u.Id).FirstOrDefault();
        IDomainEvent? raised = kind switch
        {
            TriggerEvent.AbilityCast => new AbilityCastEvent(battle.CurrentTick, actor.Id, ProbeAbility, target?.Id),
            TriggerEvent.AttackExecuted => target is null
                ? null
                : new AttackExecutedEvent(battle.CurrentTick, actor.Id, target.Id, ProbeDamage, IsCritical: false),
            TriggerEvent.AugmentAttached => new AugmentAttachedEvent(battle.CurrentTick, actor.Id, ProbeAugment),
            _ => throw new HarnessFaultException($"The harness raises {kind} another way, not by publishing it.")
        };
        if (raised is not null)
        {
            battle.EventBus.Publish(raised);
        }

        return raised is not null;
    }

    // A unit shifts as the tick service moves it: a blink to an open neighbor, then the shift notice.
    private static bool TryShift(ArenaRoster arena, Unit actor)
    {
        BattleAggregate battle = arena.Battle;
        HexCoord from = arena.PositionOf(actor);
        foreach (HexCoord to in battle.Grid.GetValidNeighbors(from))
        {
            if (!battle.Grid.IsOccupied(to) && battle.TryBlinkUnit(actor.Id, to))
            {
                battle.NotifyUnitShifted(actor.Id, from, to, wasForced: false);
                return true;
            }
        }

        return false;
    }

    private static Faction Opposing(Faction faction) => faction == Faction.Player ? Faction.Enemy : Faction.Player;
}
