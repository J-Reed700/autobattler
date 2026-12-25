using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>One combat phase a boss shifts into when its HP falls to or below a threshold.</summary>
/// <param name="Name">The phase's display name.</param>
/// <param name="HpThresholdPercent">Fraction of Max HP (in (0, 1)) at or below which this phase activates.</param>
/// <param name="MovementArchetype">The movement archetype the boss adopts in this phase.</param>
/// <param name="TargetingPriority">The targeting priority the boss adopts in this phase.</param>
/// <param name="Transition">How waves, threat, and squad orders react on entering this phase.</param>
/// <param name="TransitionEffects">One-shot effects executed when entering this phase.</param>
/// <param name="PhaseAbility">The escalated active ability that replaces the boss's base ability while this phase is active, or null where the phase keeps the base ability.</param>
public sealed record BossPhaseDefinition(
    string Name,
    double HpThresholdPercent,
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    BossPhaseTransition Transition,
    IReadOnlyList<EffectStep> TransitionEffects,
    AbilityDefinition? PhaseAbility)
{
    /// <summary>Whether a living unit with <paramref name="currentHp"/> of <paramref name="maxHp"/> has crossed into this phase.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="currentHp"/> is negative or <paramref name="maxHp"/> is not positive.</exception>
    public bool IsTriggeredAt(int currentHp, int maxHp)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(currentHp);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(maxHp, 0);
        return currentHp > 0 && (double)currentHp / maxHp <= HpThresholdPercent;
    }
}
