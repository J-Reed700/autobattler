using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The choice pays or costs Salvage; a cost the run can't pay is refused before any outcome applies.</summary>
internal sealed class ShrineSalvageOutcome : IShrineOutcome
{
    public bool OffersBenefit(AnomalyChoiceDefinition choice) => choice.Resources.SalvageDelta > 0;

    public RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng) =>
        state with { Resources = state.Resources with { Salvage = state.Resources.Salvage + choice.Resources.SalvageDelta } };
}
