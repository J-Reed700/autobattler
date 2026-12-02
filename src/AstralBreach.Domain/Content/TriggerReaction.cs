using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>The event a trigger answers, whose event it takes, how early it answers, and the effects it runs in answer.</summary>
/// <param name="EventKind">
/// The kind of event the trigger answers, such as "AbilityCast", "ShieldGained", "UnitDied", "AttackExecuted" or
/// "PulseStarted"; empty for a trigger that only grants stats.
/// </param>
/// <param name="Priority">When the trigger answers among the triggers that answer the same event.</param>
/// <param name="OwnerOnly">Whether the trigger answers only events whose actor is the unit it is on.</param>
/// <param name="AlliedOnly">Whether the trigger answers only events whose actor is an ally.</param>
/// <param name="Effects">The effects the trigger runs in answer.</param>
public sealed record TriggerReaction(
    string EventKind,
    TriggerPriority Priority,
    bool OwnerOnly,
    bool AlliedOnly,
    IReadOnlyList<EffectStep> Effects)
{
    private const string UnitDiedKind = "UnitDied";

    /// <summary>Whether the trigger answers events at all; one that names no event or runs no effects only grants stats.</summary>
    public bool AnswersEvents => !string.IsNullOrWhiteSpace(EventKind) && Effects.Count > 0;

    /// <summary>
    /// Whether the trigger answers the death of the unit it is on, which it must still hear after that unit has
    /// left the board.
    /// </summary>
    public bool AnswersOwnerDeath => OwnerOnly && string.Equals(EventKind, UnitDiedKind, StringComparison.OrdinalIgnoreCase);
}
