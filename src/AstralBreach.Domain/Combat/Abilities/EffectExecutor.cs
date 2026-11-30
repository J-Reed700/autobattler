using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities;

/// <summary>Runs effects with the standard rule for every kind of effect part content can name.</summary>
public sealed class EffectExecutor : IEffectExecutor
{
    private readonly EffectKinds _kinds = StandardEffectKinds.Create();

    public IReadOnlySet<Type> SupportedKinds => _kinds.All;

    public void Execute(IReadOnlyList<EffectStep> steps, EffectContext context)
    {
        ArgumentNullException.ThrowIfNull(steps);
        foreach (EffectStep step in steps)
        {
            _kinds.Run(step, context);
        }
    }
}
