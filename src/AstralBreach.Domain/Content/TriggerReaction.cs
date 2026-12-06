using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>The event a trigger answers, whose events it takes, how early it answers, and the effects it runs in answer.</summary>
/// <param name="Event">The kind of event the trigger answers.</param>
/// <param name="Priority">When the trigger answers among the triggers that answer the same event.</param>
/// <param name="Scope">Whose events the trigger answers, by the unit each is about.</param>
/// <param name="Effects">The effects the trigger runs in answer; content states at least one.</param>
/// <param name="AfterActivations">Number of matching activations before the trigger fires (1 fires on the first match).</param>
/// <param name="FireOnce">Whether the trigger fires at most once per unit instance and then deactivates.</param>
public sealed record TriggerReaction(
    DomainEventKind Event,
    TriggerPriority Priority,
    TriggerScope Scope,
    IReadOnlyList<EffectStep> Effects,
    int AfterActivations = 1,
    bool FireOnce = false);
