using AstralBreach.Application.Snapshots;
using AstralBreach.Audio.Cues;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>What the screen plays and says once the battle has accepted a card's play.</summary>
/// <param name="Sound">The cue the play makes, if any.</param>
/// <param name="Toast">The toast that confirms the play.</param>
internal sealed record CardPlayFeedback(SfxCueId? Sound, string Toast)
{
    /// <summary>The feedback for playing <paramref name="card"/>, a play that promoted a unit when <paramref name="wasPromotion"/>.</summary>
    public static CardPlayFeedback For(CardSnapshot card, bool wasPromotion) => wasPromotion
        ? new CardPlayFeedback(SfxCueId.Promote, $"{card.Profile.Name} PROMOTED!")
        : new CardPlayFeedback(PlaySound(card), $"Played {card.Profile.Name}.");

    // A legendary hero's deploy cue comes from the battle's deploy event, so playing its card adds none.
    private static SfxCueId? PlaySound(CardSnapshot card)
    {
        if (card.Profile.CardType is not (CardType.Unit or CardType.Banner))
        {
            return SfxCueId.AbilityCast;
        }

        return card.Payload.IsLegendaryHero ? null : SfxCueId.Deploy;
    }
}
