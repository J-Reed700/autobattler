using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>One kind of thing a shrine choice can do to the run; see <see cref="ShrineResolution"/>.</summary>
internal interface IShrineOutcome
{
    /// <summary>Whether <paramref name="choice"/> offers a positive gain or deck change of this outcome's kind.</summary>
    bool OffersBenefit(AnomalyChoiceDefinition choice);

    /// <summary>The run once <paramref name="choice"/>'s outcome of this kind applies; unchanged when it has none.</summary>
    RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng);
}
