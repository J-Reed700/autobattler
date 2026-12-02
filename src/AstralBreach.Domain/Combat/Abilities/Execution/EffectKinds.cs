using System.Collections.Frozen;
using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>
/// Every rule the executor has, by category. Rules are stateless and get this table with each call, so a rule
/// that holds other parts (a targeted step, a polarity step, an amount built on another) runs them through it.
/// </summary>
internal sealed class EffectKinds
{
    public EffectKinds(
        IEnumerable<IStepRunner> steps,
        IEnumerable<ITargetChooser> selectors,
        IEnumerable<IActionRunner> actions,
        IEnumerable<IAmountRule> amounts,
        IEnumerable<IRiderRule> riders)
    {
        Steps = new KindTable<IStepRunner>(steps);
        Selectors = new KindTable<ITargetChooser>(selectors);
        Actions = new KindTable<IActionRunner>(actions);
        Amounts = new KindTable<IAmountRule>(amounts);
        Riders = new KindTable<IRiderRule>(riders);
        All = Steps.Kinds
            .Concat(Selectors.Kinds)
            .Concat(Actions.Kinds)
            .Concat(Amounts.Kinds)
            .Concat(Riders.Kinds)
            .ToFrozenSet();
    }

    public KindTable<IStepRunner> Steps { get; }

    public KindTable<ITargetChooser> Selectors { get; }

    public KindTable<IActionRunner> Actions { get; }

    public KindTable<IAmountRule> Amounts { get; }

    public KindTable<IRiderRule> Riders { get; }

    public IReadOnlySet<Type> All { get; }

    public void Run(EffectStep step, EffectContext context) => Steps.For(step).Run(step, context, this);
}
