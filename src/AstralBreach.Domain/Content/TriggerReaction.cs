using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>The event a trigger answers, whose events it takes, how early it answers, and the effects it runs in answer.</summary>
/// <param name="Event">The kind of event the trigger answers.</param>
/// <param name="Priority">When the trigger answers among the triggers that answer the same event.</param>
/// <param name="Scope">Whose events the trigger answers, by the unit each is about.</param>
/// <param name="Effects">The effects the trigger runs in answer; content states at least one.</param>
public sealed record TriggerReaction(
    DomainEventKind Event,
    TriggerPriority Priority,
    TriggerScope Scope,
    IReadOnlyList<EffectStep> Effects);
