using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The choice raises or lowers max HP, never below <see cref="RunResources.MinimumMaxHp"/>. A raise also repairs the
/// hull by as much, unless the choice changes HP itself; a cut leaves the hull no fuller than its new max.
/// </summary>
internal sealed class ShrineMaxHpOutcome : IShrineOutcome
{
    public bool OffersBenefit(AnomalyChoiceDefinition choice) => choice.Resources.MaxHpDelta > 0;

    public RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng)
    {
        AnomalyResourceChange change = choice.Resources;
        if (change.MaxHpDelta == 0)
        {
            return state;
        }

        RunResources before = state.Resources;
        int maxHp = Math.Max(RunResources.MinimumMaxHp, before.MaxHp + change.MaxHpDelta);
        int currentHp = change.MaxHpDelta > 0 && change.HpDelta == 0 ? Math.Min(maxHp, before.CurrentHp + (maxHp - before.MaxHp))
            : change.MaxHpDelta < 0 ? Math.Min(before.CurrentHp, maxHp)
            : before.CurrentHp;
        return state with { Resources = before with { MaxHp = maxHp, CurrentHp = currentHp } };
    }
}
