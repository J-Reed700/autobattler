using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The rules a pending battle reward keeps; see <see cref="RunRestoreRules"/>. Runs after <see cref="RunPhaseRules"/>,
/// so a reward is only held on the battle node it was won on.
/// </summary>
internal static class RunRewardRules
{
    /// <exception cref="UnreachableStateException">The reward breaks one of the rules.</exception>
    public static void Check(RunMemento memento, ActMap map)
    {
        if (memento.PendingReward is not { } reward || memento.CurrentNodeId is not { } battleNodeId)
        {
            return;
        }

        CheckDrops(reward, map.GetNode(battleNodeId));
        CheckClaims(reward);
    }

    /// <summary>
    /// A won battle drops each card choice at an upgrade level of its own and pays out its Salvage. Both major spoils may
    /// be taken exactly when the battle was on an apex node (<see cref="MapNode.IsApex"/>).
    /// </summary>
    private static void CheckDrops(BattleRewardState reward, MapNode battleNode)
    {
        UnreachableStateException.ThrowUnless(
            reward.CardUpgradeLevels.Count == reward.CardChoices.Count,
            $"Saved reward has {reward.CardUpgradeLevels.Count} upgrade levels for {reward.CardChoices.Count} card choices.");
        UnreachableStateException.ThrowUnless(
            reward.SalvageReward >= 0,
            $"Saved reward pays {reward.SalvageReward} Salvage; a reward never takes Salvage away.");
        UnreachableStateException.ThrowUnless(
            !reward.AllowBothMajorSpoils || battleNode.IsApex,
            $"Saved reward allows both major spoils after a battle on node {battleNode.Id}, which is not an apex.");
        UnreachableStateException.ThrowUnless(
            reward.AllowBothMajorSpoils || !battleNode.IsApex,
            $"Saved reward refuses both major spoils after a battle on apex node {battleNode.Id}.");
    }

    /// <summary>
    /// Only a spoil that dropped can be claimed, and the relic and the item exclude each other unless both are allowed.
    /// </summary>
    private static void CheckClaims(BattleRewardState reward)
    {
        RequireDropped(reward.CardClaimed, reward.CardChoices.Count > 0, "card");
        RequireDropped(reward.RelicClaimed, reward.RelicReward.HasValue, "relic");
        RequireDropped(reward.ItemClaimed, reward.ItemReward.HasValue, "item");
        RequireDropped(reward.CosmeticClaimed, reward.CosmeticReward.HasValue, "cosmetic");
        UnreachableStateException.ThrowUnless(
            !(reward.RelicClaimed && reward.ItemClaimed) || reward.AllowBothMajorSpoils,
            "Saved reward has both its relic and its item claimed, but only one of them was allowed.");
    }

    private static void RequireDropped(bool claimed, bool dropped, string spoil) =>
        UnreachableStateException.ThrowUnless(!claimed || dropped, $"Saved reward has its {spoil} claimed but dropped none.");
}
