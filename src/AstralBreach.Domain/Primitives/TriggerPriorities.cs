namespace AstralBreach.Domain.Primitives;

/// <summary>Explicit execution rank owner for <see cref="TriggerPriority"/>.</summary>
public static class TriggerPriorities
{
    /// <summary>Lower ranks execute before higher ranks when listeners answer the same event.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="priority"/> is not a <see cref="TriggerPriority"/> member.</exception>
    public static int Rank(TriggerPriority priority) => priority switch
    {
        TriggerPriority.Innate => 0,
        TriggerPriority.Augment => 1,
        TriggerPriority.Status => 2,
        TriggerPriority.Relic => 3,
        TriggerPriority.Global => 4,
        TriggerPriority.Doctrine => 5,
        _ => throw new ArgumentOutOfRangeException(nameof(priority), priority, "Undefined trigger priority.")
    };
}
