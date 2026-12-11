using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The choice grants a random unowned relic, if any is left.</summary>
internal sealed class ShrineRelicOutcome : IShrineOutcome
{
    public bool OffersBenefit(AnomalyChoiceDefinition choice) => choice.Loadout.GrantRandomRelic;

    public RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng)
    {
        if (!choice.Loadout.GrantRandomRelic)
        {
            return state;
        }

        List<RelicDefinition> relics = RunPickers.UnownedRelics(state, content).Pick(count: 1, rng, preferRare: false);
        return relics.Count > 0 ? state with { Loadout = state.Loadout.Gaining(relics[0].Id) } : state;
    }
}
