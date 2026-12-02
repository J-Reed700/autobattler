using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities;

/// <summary>
/// Runs effects: each step in order, every part of a step by the rule for its kind. SupportedKinds lists every
/// kind of effect part there is a rule for, so content can be checked before a battle runs it.
/// </summary>
public interface IEffectExecutor
{
    IReadOnlySet<Type> SupportedKinds { get; }

    void Execute(IReadOnlyList<EffectStep> steps, EffectContext context);
}
