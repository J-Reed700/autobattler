using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>Raises one stat by the amount; an amount of 0 or less changes nothing.</summary>
internal sealed class BuffStatRunner : ActionRunner<BuffStatAction>
{
    protected override void Apply(BuffStatAction action, StepRun run, Unit target)
    {
        int amount = run.Evaluate(action.Amount, target);
        if (amount > 0)
        {
            run.Battle.BuffUnitStats(target.Id, ModifierFor(action.Stat, amount));
        }
    }

    private static StatModifier ModifierFor(BuffableStat stat, int amount) => stat switch
    {
        BuffableStat.Attack => new StatModifier { Attack = amount },
        BuffableStat.Flux => new StatModifier { Flux = amount },
        BuffableStat.Armor => new StatModifier { Armor = amount },
        _ => throw new ArgumentOutOfRangeException(nameof(stat), stat, "Unknown buffable stat."),
    };
}
