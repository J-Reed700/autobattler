using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A trigger: an augment, an armament, a relic's or a unit's built-in reaction to battle events.</summary>
/// <param name="Id">The trigger's ID.</param>
/// <param name="Name">The name the trigger is shown by.</param>
/// <param name="Description">What the trigger does, in words.</param>
/// <param name="Reaction">The event the trigger answers and the effects it runs in answer; none for equipment that only grants stats.</param>
/// <param name="Attachment">What attaching the trigger to a unit gives that unit.</param>
public sealed record TriggerDefinition(
    AugmentDefId Id,
    string Name,
    string Description,
    TriggerReaction? Reaction,
    TriggerAttachment Attachment);
