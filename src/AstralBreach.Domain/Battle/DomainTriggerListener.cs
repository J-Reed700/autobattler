using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Data-driven Domain Event listener powering Innate Unit Passives, Attached Augments, and Relics.
/// </summary>
public sealed class DomainTriggerListener : IDomainEventListener
{
    private readonly IBattleCombatContext _battle;
    private readonly IEffectExecutor _effects;
    private readonly TriggerReaction _reaction;
    private readonly UnitId? _ownerUnitId;
    private readonly Faction _ownerFaction;
    private readonly bool _isOwnerDeathTrigger;
    private bool _hasFiredOwnerDeath;

    public DomainTriggerListener(
        IBattleCombatContext battle,
        IEffectExecutor effects,
        TriggerReaction reaction,
        UnitId? ownerUnitId,
        Faction ownerFaction)
    {
        _battle = battle ?? throw new ArgumentNullException(nameof(battle));
        _effects = effects ?? throw new ArgumentNullException(nameof(effects));
        _reaction = reaction ?? throw new ArgumentNullException(nameof(reaction));
        _ownerUnitId = ownerUnitId;
        _ownerFaction = ownerFaction;
        _isOwnerDeathTrigger = _ownerUnitId.HasValue
            && _reaction.Scope == TriggerScope.Owner
            && _reaction.Event == DomainEventKinds.For<UnitDiedEvent>();
    }

    public TriggerPriority Priority => _reaction.Priority;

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
        if (domainEvent.GetType() != _reaction.Event.EventType)
        {
            return;
        }

        if (!MatchesScope(domainEvent))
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
        HexCoord? sourceHex = domainEvent is UnitDiedEvent died && _ownerUnitId.HasValue && died.UnitId == _ownerUnitId.Value
            ? died.LastPosition
            : source is not null ? _battle.Grid.GetUnitPosition(source.Id) : null;

        var context = new EffectContext(
            Battle: _battle,
            SourceUnit: source,
            SourceFaction: _ownerFaction,
            PrimaryTarget: TargetOf(domainEvent),
            TargetHex: sourceHex,
            SourceHex: sourceHex,
            XValue: 0);

        _effects.Execute(_reaction.Effects, context);
    }

    private bool MatchesScope(IDomainEvent domainEvent)
    {
        switch (_reaction.Scope)
        {
            case TriggerScope.Any:
                return true;
            case TriggerScope.Owner:
                return _ownerUnitId.HasValue && DomainEventKinds.ActorOf(_reaction.Event, domainEvent) == _ownerUnitId.Value;
            case TriggerScope.Allied:
                Unit? actor = _battle.GetUnit(DomainEventKinds.ActorOf(_reaction.Event, domainEvent));
                return actor is not null && actor.Faction == _ownerFaction;
            default:
                throw new InvalidOperationException($"The trigger's scope {_reaction.Scope} is not one the listener knows.");
        }
    }

    private Unit? TargetOf(IDomainEvent domainEvent)
    {
        UnitId? targetId = DomainEventKinds.TargetOf(_reaction.Event, domainEvent);
        return targetId.HasValue ? _battle.GetUnit(targetId.Value) : null;
    }
}
