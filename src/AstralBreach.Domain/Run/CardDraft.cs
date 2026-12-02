using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The cards a won battle offers, of which the player may claim one. <see cref="UpgradeLevels"/> holds the upgrade level
/// each choice drops with, one per choice, in the same order.
/// </summary>
public sealed record CardDraft(IReadOnlyList<CardDefId> Choices, IReadOnlyList<int> UpgradeLevels, bool Claimed)
{
    /// <summary>The upgrade level the card offered at <paramref name="choiceIndex"/> drops with.</summary>
    public int UpgradeLevel(int choiceIndex) => UpgradeLevels[choiceIndex];

    /// <summary>Why <paramref name="cardId"/> can't be claimed now, or <see cref="RunOperationError.None"/> when it can.</summary>
    internal RunOperationError ClaimRefusal(CardDefId cardId) => Claimed ? RunOperationError.CardAlreadyClaimed
        : !Choices.Contains(cardId) ? RunOperationError.CardNotOffered
        : RunOperationError.None;

    /// <summary>The upgrade level an offered card drops with; a card offered twice drops with its first offer's.</summary>
    internal int UpgradeLevelOf(CardDefId cardId) => UpgradeLevel(Choices.ToList().IndexOf(cardId));
}
