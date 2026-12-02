using System.Collections.Frozen;
using System.Runtime.CompilerServices;

namespace AstralBreach.Domain.Events;

/// <summary>
/// The event kinds that content triggers can listen for. The set is read from the event types themselves,
/// so adding an event type makes its kind valid without maintaining a separate list.
/// </summary>
public static class DomainEventKinds
{
    /// <summary>
    /// Returns every <see cref="IDomainEvent.EventKind"/> declared by an event type in the Domain assembly,
    /// compared case-insensitively to match how triggers are dispatched.
    /// </summary>
    public static IReadOnlySet<string> Discover()
    {
        var kinds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Type type in typeof(IDomainEvent).Assembly.GetTypes())
        {
            if (type.IsAbstract || type.IsInterface || !typeof(IDomainEvent).IsAssignableFrom(type))
            {
                continue;
            }

            // EventKind is a per-type constant, so an instance built without running a constructor
            // reports it without needing real event data.
            var sample = (IDomainEvent)RuntimeHelpers.GetUninitializedObject(type);
            if (!kinds.Add(sample.EventKind))
            {
                throw new InvalidOperationException(
                    $"Event kind '{sample.EventKind}' is declared by more than one event type, so triggers on it would be ambiguous.");
            }
        }

        return kinds.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
    }
}
