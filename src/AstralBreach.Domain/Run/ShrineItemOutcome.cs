using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The choice grants an item drawn from the whole pool, every item equally likely, into the stash.</summary>
internal sealed class ShrineItemOutcome : IShrineOutcome
{
    public bool OffersBenefit(AnomalyChoiceDefinition choice) => choice.Loadout.GrantRandomItem;

    public RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng)
    {
        if (!choice.Loadout.GrantRandomItem || content.ItemPool.IsEmpty)
        {
            return state;
        }

        ItemDefId itemId = content.ItemPool[rng.NextInt(content.ItemPool.Length)].Id;
        return state with { Loadout = state.Loadout.Stashing(itemId) };
    }
}
