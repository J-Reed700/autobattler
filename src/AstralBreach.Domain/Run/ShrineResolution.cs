using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Answering the shrine's event: the chosen choice's outcomes apply in a fixed order, all drawing from one random step,
/// and the run returns to the map telling what happened, or is lost when the choice destroyed the hull.
/// </summary>
internal static class ShrineResolution
{
    private const ulong ShrineSalt = 0xA4093822299F31D0UL;

    /// <summary>The order the outcomes apply in, which is also the order they draw from the step's generator.</summary>
    private static readonly ImmutableArray<IShrineOutcome> Outcomes =
    [
        new ShrineSalvageOutcome(),
        new ShrineMaxHpOutcome(),
        new ShrineHpOutcome(),
        new ShrineRelicOutcome(),
        new ShrineItemOutcome(),
        new ShrineCardOutcome(),
        new ShrineUpgradeOutcome(),
        new ShrineRemovalOutcome()
    ];

    public static RunChange Resolve(RunState state, RunContent content, int choiceIndex)
    {
        if (state.Position.Room is not ShrineRoom shrine)
        {
            return RunChange.Refused(RunOperationError.WrongPhase);
        }

        AnomalyEventDefinition anomaly = content.AnomalyEvents[shrine.EventId];
        if (choiceIndex < 0 || choiceIndex >= anomaly.Choices.Count)
        {
            return RunChange.Refused(RunOperationError.InvalidChoiceIndex);
        }

        AnomalyChoiceDefinition choice = anomaly.Choices[choiceIndex];
        if (!choice.Resources.IsAffordableWith(state.Resources.Salvage))
        {
            return RunChange.Refused(RunOperationError.InsufficientSalvage);
        }

        if (ShrineUpgradeOutcome.IsPureUpgradeBlocked(state.Deck, choice))
        {
            return RunChange.Refused(RunOperationError.CardAlreadyUpgraded);
        }

        (RunState stepped, DeterministicRng rng) = state.Step(ShrineSalt);
        RunState resolved = Outcomes.Aggregate(stepped, (current, outcome) => outcome.Apply(current, choice, content, rng));
        return RunChange.To(resolved.Resources.CurrentHp <= 0
            ? resolved.Lost(RoomOutcome.ShrineChoice(choice.ResultText))
            : resolved.BackOnMap(RoomOutcome.ShrineChoice(choice.ResultText)));
    }
}
