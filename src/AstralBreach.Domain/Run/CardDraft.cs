using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The cards a won battle offers, of which the player may claim one. <see cref="UpgradeLevels"/> holds the upgrade level
/// and <see cref="StartingTiers"/> holds the starting deployment tier each choice drops with, in the same order.
/// </summary>
public sealed record CardDraft(
    IReadOnlyList<CardDefId> Choices,
    IReadOnlyList<int> UpgradeLevels,
    IReadOnlyList<int> StartingTiers,
    bool Claimed)
{
    /// <summary>The upgrade level the card offered at <paramref name="choiceIndex"/> drops with.</summary>
    public int UpgradeLevel(int choiceIndex) => UpgradeLevels[choiceIndex];

    /// <summary>The starting deployment tier the card offered at <paramref name="choiceIndex"/> drops with.</summary>
    public int StartingTier(int choiceIndex) => StartingTiers[choiceIndex];

    /// <summary>Why <paramref name="cardId"/> can't be claimed now, or <see cref="RunOperationError.None"/> when it can.</summary>
    internal RunOperationError ClaimRefusal(CardDefId cardId) => Claimed ? RunOperationError.CardAlreadyClaimed
        : !Choices.Contains(cardId) ? RunOperationError.CardNotOffered
        : RunOperationError.None;

    /// <summary>The upgrade level an offered card drops with; a card offered twice drops with its first offer's.</summary>
    /// <exception cref="KeyNotFoundException"><paramref name="cardId"/> is not in <see cref="Choices"/>.</exception>
    internal int UpgradeLevelOf(CardDefId cardId) => UpgradeLevel(IndexOf(cardId));

    /// <summary>The starting tier an offered card drops with; a card offered twice drops with its first offer's.</summary>
    /// <exception cref="KeyNotFoundException"><paramref name="cardId"/> is not in <see cref="Choices"/>.</exception>
    internal int StartingTierOf(CardDefId cardId) => StartingTier(IndexOf(cardId));

    private int IndexOf(CardDefId cardId)
    {
        for (int i = 0; i < Choices.Count; i++)
        {
            if (Choices[i] == cardId)
            {
                return i;
            }
        }

        throw new KeyNotFoundException($"Card '{cardId.Value}' is not offered in this draft.");
    }
}
