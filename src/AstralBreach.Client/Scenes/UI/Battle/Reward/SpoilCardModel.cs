using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>What a major spoil's card in the reward modal shows: the elite relic or the cybernetic gear.</summary>
/// <param name="ArtKind">The spoil's diorama art kind.</param>
/// <param name="Eyebrow">The kind of spoil, over its name.</param>
/// <param name="RarityText">The spoil's rarity, on its badge.</param>
/// <param name="Title">The spoil's name.</param>
/// <param name="Description">What the spoil does.</param>
/// <param name="ButtonText">The claim button's text, which says when the spoil is claimed or forfeited.</param>
/// <param name="State">Whether the spoil can still be claimed.</param>
internal sealed record SpoilCardModel(
    CardArtKind ArtKind,
    string Eyebrow,
    string RarityText,
    string Title,
    string Description,
    string ButtonText,
    SpoilState State)
{
    /// <summary>Whether the spoil is claimed or forfeited, so its card no longer answers the pointer.</summary>
    public bool IsLocked => State != SpoilState.Open;

    /// <summary>The card of <paramref name="relic"/>, defined by <paramref name="definition"/>, offered as <paramref name="offer"/> says.</summary>
    public static SpoilCardModel ForRelic(
        ClaimableRewardSnapshot<RelicDefId> relic,
        RelicDefinition definition,
        MajorSpoilsOffer offer) =>
        new(
            definition.ArtKind ?? throw new InvalidOperationException($"Relic '{definition.Id.Value}' has no art kind."),
            "ELITE RELIC",
            BadgeText.For(definition.Rarity),
            definition.Name,
            definition.Description,
            ClaimText(StateOf(relic), offer, "CHOOSE RELIC", "CLAIM RELIC"),
            StateOf(relic));

    /// <summary>The card of <paramref name="item"/>, defined by <paramref name="definition"/>, offered as <paramref name="offer"/> says.</summary>
    public static SpoilCardModel ForItem(
        ClaimableRewardSnapshot<ItemDefId> item,
        ItemDefinition definition,
        MajorSpoilsOffer offer) =>
        new(
            definition.ArtKind ?? throw new InvalidOperationException($"Item '{definition.Id.Value}' has no art kind."),
            "CYBERNETIC GEAR",
            BadgeText.For(definition.Rarity),
            definition.Name,
            definition.Description,
            ClaimText(StateOf(item), offer, "CHOOSE GEAR", "CLAIM GEAR"),
            StateOf(item));

    private static SpoilState StateOf<TId>(ClaimableRewardSnapshot<TId> spoil) => spoil switch
    {
        { Claimed: true } => SpoilState.Claimed,
        { Forfeited: true } => SpoilState.Forfeited,
        _ => SpoilState.Open
    };

    // An open spoil the player must choose between asks to be chosen; one they may simply take asks to be claimed.
    private static string ClaimText(SpoilState state, MajorSpoilsOffer offer, string choose, string claim) => state switch
    {
        SpoilState.Claimed => "CLAIMED",
        SpoilState.Forfeited => "FORFEITED",
        SpoilState.Open => OpenClaimText(offer, choose, claim),
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unsupported spoil state.")
    };

    private static string OpenClaimText(MajorSpoilsOffer offer, string choose, string claim) => offer switch
    {
        MajorSpoilsOffer.EitherOne => choose,
        MajorSpoilsOffer.AtMostOne or MajorSpoilsOffer.Both => claim,
        _ => throw new ArgumentOutOfRangeException(nameof(offer), offer, "Unsupported major spoils offer.")
    };
}
