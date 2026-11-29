using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Data-driven Domain Event listener powering Innate Unit Passives, Attached Augments, and Relics.
/// </summary>
public sealed class DomainTriggerListener : IDomainEventListener
{
    private readonly IBattleCombatContext _battle;
    private readonly IAbilityEffectRegistry _effects;
    private readonly TriggerDefinition _definition;
    private readonly UnitId? _ownerUnitId;
    private readonly Faction _ownerFaction;
    private readonly bool _isOwnerDeathTrigger;
    private bool _hasFiredOwnerDeath;

    public DomainTriggerListener(
        IBattleCombatContext battle,
        IAbilityEffectRegistry effects,
        TriggerDefinition definition,
        UnitId? ownerUnitId,
        Faction ownerFaction)
    {
        _battle = battle ?? throw new ArgumentNullException(nameof(battle));
        _effects = effects ?? throw new ArgumentNullException(nameof(effects));
        _definition = definition ?? throw new ArgumentNullException(nameof(definition));
        _ownerUnitId = ownerUnitId;
        _ownerFaction = ownerFaction;
        _isOwnerDeathTrigger = _ownerUnitId.HasValue &&
            _definition.OwnerOnly &&
            string.Equals(_definition.EventKind, "UnitDied", StringComparison.OrdinalIgnoreCase);
    }

    public TriggerPriority Priority => _definition.Priority;

    public bool IsActive
    {
        get
        {
            if (!_ownerUnitId.HasValue)
            {
                return true;
            }

            if (_isOwnerDeathTrigger)
            {
                return !_hasFiredOwnerDeath;
            }

            Unit? owner = _battle.GetUnit(_ownerUnitId.Value);
            return owner is not null && owner.IsAlive;
        }
    }

    public void OnEvent(IDomainEvent domainEvent)
    {
        if (!string.Equals(domainEvent.EventKind, _definition.EventKind, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (!MatchesFilter(domainEvent))
        {
            return;
        }

        if (_isOwnerDeathTrigger)
        {
            _hasFiredOwnerDeath = true;
        }

        Unit? source = _ownerUnitId.HasValue
            ? _battle.GetUnit(_ownerUnitId.Value)
            : _battle.GetCommander(_ownerFaction);

        // Preserve dying unit's last hex position so on-death AoE augments (e.g. Volatile Reactor) fire centered on the corpse.
        Spatial.HexCoord? sourceHex = domainEvent is UnitDiedEvent died && _ownerUnitId.HasValue && died.UnitId == _ownerUnitId.Value
            ? died.LastPosition
            : source is not null ? _battle.Grid.GetUnitPosition(source.Id) : null;

        var ctx = new EffectExecutionContext(
            Battle: _battle,
            SourceUnit: source,
            SourceFaction: _ownerFaction,
            PrimaryTarget: ResolveEventTarget(domainEvent),
            TargetHex: sourceHex,
            IsAbilityEffect: true,
            SourceHex: sourceHex);

        _effects.ExecuteEffects(_definition.Effects, ctx);
    }

    private bool MatchesFilter(IDomainEvent domainEvent)
    {
        if (domainEvent is PulseStartedEvent or PolarityShiftedEvent)
        {
            return true;
        }

        UnitId? actorId = ExtractActorId(domainEvent);
        if (_definition.OwnerOnly)
        {
            return _ownerUnitId.HasValue && actorId.HasValue && actorId.Value == _ownerUnitId.Value;
        }

        if (_definition.AlliedOnly && actorId.HasValue)
        {
            Unit? actor = _battle.GetUnit(actorId.Value);
            return actor is not null && actor.Faction == _ownerFaction;
        }

        return true;
    }

    private static UnitId? ExtractActorId(IDomainEvent domainEvent) => domainEvent switch
    {
        AbilityCastEvent e => e.CasterId,
        ShieldGainedEvent e => e.TargetId,
        UnitDiedEvent e => e.UnitId,
        AttackExecutedEvent e => e.AttackerId,
        UnitDeployedEvent e => e.UnitId,
        DamageDealtEvent e => e.TargetId,
        UnitShiftedEvent e => e.UnitId,
        UnitPromotedEvent e => e.UnitId,
        AugmentAttachedEvent e => e.TargetUnitId,
        _ => null
    };

    private Unit? ResolveEventTarget(IDomainEvent domainEvent)
    {
        UnitId? targetId = domainEvent switch
        {
            AbilityCastEvent e => e.PrimaryTargetId,
            AttackExecutedEvent e => e.TargetId,
            DamageDealtEvent e => e.TargetId,
            ShieldGainedEvent e => e.TargetId,
            UnitShiftedEvent e => e.UnitId,
            UnitPromotedEvent e => e.UnitId,
            AugmentAttachedEvent e => e.TargetUnitId,
            _ => null
        };

        return targetId.HasValue ? _battle.GetUnit(targetId.Value) : null;
    }
}
