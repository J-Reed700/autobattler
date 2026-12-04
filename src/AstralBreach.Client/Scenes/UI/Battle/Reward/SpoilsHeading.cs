using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>The heading over the major spoils, when the battle dropped both: how the player may take them.</summary>
/// <param name="Text">The heading.</param>
/// <param name="Tone">Its color.</param>
internal sealed record SpoilsHeading(string Text, BattleTone Tone)
{
    /// <summary>The heading over <paramref name="spoils"/>; null when the battle dropped at most one of them.</summary>
    public static SpoilsHeading? For(MajorSpoilsSnapshot spoils) => spoils.Offer switch
    {
        MajorSpoilsOffer.AtMostOne => null,
        MajorSpoilsOffer.Both => new SpoilsHeading("APEX ELITE VICTORY — CLAIM BOTH RELIC AND CYBERNETIC GEAR", BattleTone.EnemyAccent),
        MajorSpoilsOffer.EitherOne => new SpoilsHeading(
            spoils.Settled ? "ELITE SPOIL CLAIMED" : "ELITE SPOILS — CHOOSE 1: RELIC OR CYBERNETIC GEAR",
            BattleTone.AccentBrass),
        _ => throw new ArgumentOutOfRangeException(nameof(spoils), spoils.Offer, "Unsupported major spoils offer.")
    };
}
