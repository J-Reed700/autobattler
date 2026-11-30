namespace AstralBreach.Domain.Primitives;

/// <summary>
/// What a trigger is, which orders the listeners that answer the same event: innate ones first, an encounter
/// doctrine's last.
/// </summary>
public enum TriggerPriority
{
    Innate = 0,
    Augment = 1,
    Status = 2,
    Relic = 3,
    Global = 4,

    /// <summary>A trigger of an encounter's doctrine, carried by its bearer; never offered to the player.</summary>
    Doctrine = 5
}
