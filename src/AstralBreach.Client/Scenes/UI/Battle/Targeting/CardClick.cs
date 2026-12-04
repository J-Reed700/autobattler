using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>What a click on a hand card does, decided from the battle and what the player has selected.</summary>
/// <param name="Kind">What the click does.</param>
/// <param name="Card">The clicked card, as the hand holds it now.</param>
/// <param name="Toast">What the toast says: why the card was refused, or how to aim the card just selected; empty otherwise.</param>
internal sealed record CardClick(CardClickKind Kind, CardSnapshot Card, string Toast)
{
    /// <summary>
    /// What clicking <paramref name="clicked"/> does in <paramref name="battle"/>: null when it does nothing, as when
    /// the card has left the hand or the battle is over.
    /// </summary>
    public static CardClick? For(BattleSnapshot battle, CardSnapshot clicked, BattleSelection selection)
    {
        CardSnapshot? card = battle.Deck.Hand.FirstOrDefault(c => c.InstanceId == clicked.InstanceId);
        if (card is null || battle.Flow.Outcome != BattleOutcome.InProgress)
        {
            return null;
        }

        if (!battle.Flow.CanPlayCards)
        {
            string wording = BattleCommandErrorText.ForCardPlay(BattleCommandError.CardsOnlyInCommandPhase, card.InstanceId, null, card.Cost, battle.Resources);
            return new CardClick(CardClickKind.Refused, card, wording);
        }

        if (!card.Cost.IsAffordable || !card.Cost.CanPayHealthCost)
        {
            return new CardClick(CardClickKind.Refused, card, Unaffordable(card, battle.Resources));
        }

        if (!selection.IsSelected(card))
        {
            return new CardClick(CardClickKind.Selected, card, AimPrompt(card));
        }

        // Clicking an already-selected non-targeted card (TargetRule.None) immediately casts it!
        return card.Profile.TargetRule == CardTargetRule.None
            ? new CardClick(CardClickKind.Cast, card, string.Empty)
            : new CardClick(CardClickKind.Deselected, card, string.Empty);
    }

    private static string AimPrompt(CardSnapshot card) => card.Profile.TargetRule == CardTargetRule.None
        ? $"Click any hex (or click {card.Profile.Name} again) to cast."
        : $"Select target hex for {card.Profile.Name}.";

    private static string Unaffordable(CardSnapshot card, PlayerResourcesSnapshot resources)
    {
        BattleCommandError error = !card.Cost.HasEnoughEnergy
            ? (card.Cost.Energy.IsXCost ? BattleCommandError.XCostNeedsEnergy : BattleCommandError.NotEnoughEnergy)
            : !card.Cost.HasEnoughStars
                ? BattleCommandError.NotEnoughStars
                : BattleCommandError.CommanderHpTooLow;
        return BattleCommandErrorText.ForCardPlay(error, card.InstanceId, null, card.Cost, resources);
    }
}
