using AstralBreach.Application.Ports;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// Checks a well-formed save against the running build before it is resumed. The repository only knows
/// the file is valid JSON of the right schema; it can't know whether content still matches, whether the
/// memento and map stored side by side actually belong together, whether the run's phase has the state it needs, or
/// whether every card is at an upgrade level the card rules have.
/// </summary>
internal static class SavedRunCompatibility
{
    /// <returns>The first problem found, or null when the save can be resumed.</returns>
    public static SaveProblem? FindProblem(SavedRun savedRun, IContentCatalog catalog)
    {
        string? inconsistency = DescribeMapInconsistency(savedRun.Memento, savedRun.Map)
            ?? DescribePhaseStateInconsistency(savedRun.Memento)
            ?? DescribeUpgradeLevelOutOfRange(savedRun.Memento);
        return inconsistency is null
            ? SavedRunContentReferences.FindProblem(savedRun, catalog)
            : SaveProblem.Corrupt(inconsistency);
    }

    /// <summary>
    /// A phase whose screen needs state the save doesn't hold. The act transition screen can't be shown without the
    /// transition it presents, so Continue would crash.
    /// </summary>
    private static string? DescribePhaseStateInconsistency(RunMemento memento) =>
        memento.Phase == RunPhase.ActTransition && memento.PendingActTransition is null
            ? "Saved run is in the act transition but holds no pending transition."
            : null;

    /// <summary>
    /// A card at an upgrade level the card rules don't have, in the deck or on an offer. The rules refuse it, so the run
    /// would crash the first time it showed the card's cost.
    /// </summary>
    private static string? DescribeUpgradeLevelOutOfRange(RunMemento memento)
    {
        foreach ((string holder, int level) in SavedUpgradeLevels(memento))
        {
            if (!CardInstance.IsUpgradeLevel(level))
            {
                return $"Saved {holder} is at upgrade level {level}; a card is at 0 to {CardInstance.UpgradedLevel}.";
            }
        }

        return null;
    }

    private static IEnumerable<(string Holder, int Level)> SavedUpgradeLevels(RunMemento memento)
    {
        foreach (RunCardEntry card in memento.Deck)
        {
            yield return ($"deck card {card.RunCardId}", card.UpgradeLevel);
        }

        IReadOnlyList<int> rewardLevels = memento.PendingReward?.CardUpgradeLevels ?? [];
        for (int i = 0; i < rewardLevels.Count; i++)
        {
            yield return ($"reward card choice {i}", rewardLevels[i]);
        }

        foreach (ShopCardOffer offer in memento.ActiveShop?.Cards ?? [])
        {
            yield return ($"Void Market card offer {offer.OfferIndex}", offer.UpgradeLevel);
        }

        if (memento.ActiveArmory is { } armory)
        {
            yield return ("armory requisition", armory.RequisitionUpgradeLevel);
        }
    }

    /// <summary>
    /// Caught here rather than when the player next moves, where it would surface as a crash mid-run.
    /// </summary>
    private static string? DescribeMapInconsistency(RunMemento memento, ActMap map)
    {
        if (map.ActNumber != memento.ActNumber)
        {
            return $"Saved map is for Act {map.ActNumber} but the run is in Act {memento.ActNumber}.";
        }

        if (memento.CurrentNodeId is { } currentNodeId && map.TryGetNode(currentNodeId) is null)
        {
            return $"Saved current node {currentNodeId} is not on the saved map.";
        }

        foreach (MapNodeId visitedId in memento.VisitedNodeIds)
        {
            if (map.TryGetNode(visitedId) is null)
            {
                return $"Saved visited node {visitedId} is not on the saved map.";
            }
        }

        return null;
    }
}
