using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

/// <summary>
/// Event-bus bridge registering all IStatusEffectHandler strategies cleanly under TriggerPriority.Status.
/// </summary>
public sealed class StatusEventListener : IDomainEventListener
{
    private readonly IBattleCombatContext _context;
    private readonly IReadOnlyList<IStatusEffectHandler> _handlers;

    public StatusEventListener(IBattleCombatContext context, IReadOnlyList<IStatusEffectHandler> handlers)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _handlers = handlers ?? throw new ArgumentNullException(nameof(handlers));
    }

    public TriggerPriority Priority => TriggerPriority.Status;
    public bool IsActive => true;

    public void OnEvent(IDomainEvent domainEvent)
    {
        for (int i = 0; i < _handlers.Count; i++)
        {
            _handlers[i].OnDomainEvent(_context, domainEvent);
        }
    }
}
