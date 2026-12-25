using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Answering the shrine's event: the chosen choice's outcomes apply in a fixed order, all drawing from one random step,
/// and the run returns to the map telling what happened, or is lost when the choice destroyed the hull. Also owns
/// whether a choice can be taken right now, checked against the same outcome list.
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

    /// <summary>
    /// Why a run holding <paramref name="salvage"/> and whose deck <paramref name="hasUpgradableCard"/> cannot take
    /// <paramref name="choice"/> right now, or null when it can. Pure-upgrade choices are refused when every deck card
    /// is already upgraded; choices that also offer another outcome stay selectable.
    /// </summary>
    internal static ShrineChoiceRefusal? RefusalOf(AnomalyChoiceDefinition choice, int salvage, bool hasUpgradableCard)
    {
        ArgumentNullException.ThrowIfNull(choice);
        if (!choice.Resources.IsAffordableWith(salvage))
        {
            return ShrineChoiceRefusal.InsufficientSalvage;
        }

        if (choice.Deck.UpgradeRandomCard && !hasUpgradableCard && !HasOtherBenefit(choice))
        {
            return ShrineChoiceRefusal.CardAlreadyUpgraded;
        }

        return null;
    }

    internal static IReadOnlyList<ShrineChoiceAvailability> ChoicesOf(RunState state, RunContent content)
    {
        if (state.Position.Room is not ShrineRoom shrine)
        {
            throw new InvalidOperationException("The run isn't at an anomaly shrine.");
        }

        AnomalyEventDefinition anomaly = content.AnomalyEvents[shrine.EventId];
        int salvage = state.Resources.Salvage;
        bool hasUpgradable = state.Deck.HasUpgradableCard;
        return
        [
            .. anomaly.Choices.Select((choice, index) =>
                new ShrineChoiceAvailability(
                    index,
                    choice,
                    RefusalOf(choice, salvage, hasUpgradable),
                    choice.Resources.IsAffordableWith(salvage)))
        ];
    }

    internal static RunChange Resolve(RunState state, RunContent content, int choiceIndex)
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
        if (RefusalOf(choice, state.Resources.Salvage, state.Deck.HasUpgradableCard) is { } refusal)
        {
            return RunChange.Refused(ErrorOf(refusal));
        }

        (RunState stepped, DeterministicRng rng) = state.Step(ShrineSalt);
        RunState resolved = Outcomes.Aggregate(stepped, (current, outcome) => outcome.Apply(current, choice, content, rng));
        return RunChange.To(resolved.Resources.CurrentHp <= 0
            ? resolved.Lost(RoomOutcome.ShrineChoice(choice.ResultText))
            : resolved.BackOnMap(RoomOutcome.ShrineChoice(choice.ResultText)));
    }

    private static bool HasOtherBenefit(AnomalyChoiceDefinition choice) =>
        Outcomes.Any(outcome => outcome is not ShrineUpgradeOutcome && outcome.OffersBenefit(choice));

    private static RunOperationError ErrorOf(ShrineChoiceRefusal refusal) => refusal switch
    {
        ShrineChoiceRefusal.InsufficientSalvage => RunOperationError.InsufficientSalvage,
        ShrineChoiceRefusal.CardAlreadyUpgraded => RunOperationError.CardAlreadyUpgraded,
        _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, "Unhandled shrine choice refusal.")
    };
}
