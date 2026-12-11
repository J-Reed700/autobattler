using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The choice repairs or damages the hull, within zero and max HP; at zero the run is lost.</summary>
internal sealed class ShrineHpOutcome : IShrineOutcome
{
    public bool OffersBenefit(AnomalyChoiceDefinition choice) => choice.Resources.HpDelta > 0;

    public RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng)
    {
        if (choice.Resources.HpDelta == 0)
        {
            return state;
        }

        RunResources resources = state.Resources;
        return state with { Resources = resources with { CurrentHp = Math.Clamp(resources.CurrentHp + choice.Resources.HpDelta, 0, resources.MaxHp) } };
    }
}
