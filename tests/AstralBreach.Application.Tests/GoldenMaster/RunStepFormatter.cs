using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>
/// Renders one run step as a single readable golden line: the run state the step started from, what was on
/// offer, and the action taken. Operation messages are left out because they are UI text that may change.
/// </summary>
internal static class RunStepFormatter
{
    private const string Nothing = "-";

    public static string Format(int step, RunSnapshot snapshot, string action)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{step:D3} | act {snapshot.ActNumber} | {snapshot.Phase} | node {DescribeNode(snapshot)} | " +
            $"hp {snapshot.CurrentHp}/{snapshot.MaxHp} | salvage {snapshot.Salvage} | " +
            $"deck {snapshot.Deck.Count} #{DeckHash(snapshot.Deck):X16} | relics [{Join(snapshot.Relics.Select(r => r.Id))}] | " +
            $"stash [{Join(snapshot.ItemStash ?? [])}] | equipped [{Join(snapshot.CommanderEquippedItemIds ?? [])}] | " +
            $"offers {DescribeOffers(snapshot)} | -> {action}");
    }

    private static string DescribeNode(RunSnapshot snapshot)
    {
        if (!snapshot.CurrentNodeId.HasValue)
        {
            return Nothing;
        }

        MapNode node = snapshot.Map.GetNode(snapshot.CurrentNodeId.Value);
        return string.Create(CultureInfo.InvariantCulture, $"{node.Id.Value}:{node.NodeType}");
    }

    private static string DescribeOffers(RunSnapshot snapshot) => snapshot.Phase switch
    {
        RunPhase.MapNavigation => "reach " + Join(snapshot.ReachableNodeIds.Select(id => DescribeMapNode(snapshot.Map.GetNode(id)))),
        RunPhase.InBattle => DescribeEncounter(snapshot),
        RunPhase.BattleReward => DescribeReward(RunPhaseState.Require(snapshot.PendingReward, snapshot.Phase)),
        RunPhase.VoidMarket => DescribeShop(RunPhaseState.Require(snapshot.ActiveShop, snapshot.Phase)),
        RunPhase.AnomalyShrine => DescribeEvent(RunPhaseState.Require(snapshot.ActiveEvent, snapshot.Phase)),
        RunPhase.TreasureVault => DescribeVault(RunPhaseState.Require(snapshot.ActiveVault, snapshot.Phase)),
        RunPhase.ArmoryRelay => DescribeArmory(RunPhaseState.Require(snapshot.ActiveArmory, snapshot.Phase)),
        RunPhase.ActTransition => DescribeActTransition(RunPhaseState.Require(snapshot.PendingActTransition, snapshot.Phase)),
        _ => Nothing
    };

    private static string DescribeEncounter(RunSnapshot snapshot)
    {
        MapNodeId node = snapshot.CurrentNodeId
            ?? throw new InvalidOperationException($"Run is in phase {snapshot.Phase} but has no current node.");
        return "encounter " + snapshot.Map.GetNode(node).EncounterId;
    }

    private static string DescribeEvent(AnomalyEventDefinition anomaly) =>
        string.Create(CultureInfo.InvariantCulture, $"event {anomaly.Id} choices {anomaly.Choices.Count}");

    private static string DescribeVault(VaultCacheState vault) => string.Create(
        CultureInfo.InvariantCulture,
        $"item {OrNothing(vault.OfferedItemId)} relic {OrNothing(vault.OfferedRelicId)} salvage {vault.SalvageOffer}");

    private static string DescribeArmory(ArmoryRelayState armory) => string.Create(
        CultureInfo.InvariantCulture,
        $"gear {Join(armory.GearChoices)} cards {Join(armory.RequisitionCards)} upgrade {armory.RequisitionUpgradeLevel}");

    private static string DescribeActTransition(ActTransitionState transition) =>
        $"relics {Join(transition.RelicChoices)} claimed {OrNothing(transition.ClaimedRelicId)}";

    private static string DescribeMapNode(MapNode node) =>
        string.Create(CultureInfo.InvariantCulture, $"{node.Id.Value}:{node.NodeType}:{node.Modifier}");

    private static string DescribeReward(BattleRewardState reward) => string.Create(
        CultureInfo.InvariantCulture,
        $"salvage {reward.SalvageReward} cards {Join(reward.CardChoices)} upgrades {Join(reward.CardUpgradeLevels ?? [])} " +
        $"relic {OrNothing(reward.RelicReward)} item {OrNothing(reward.ItemReward)} " +
        $"cosmetic {OrNothing(reward.CosmeticReward)} both {reward.AllowBothMajorSpoils}");

    private static string DescribeShop(ShopState shop) => string.Create(
        CultureInfo.InvariantCulture,
        $"cards {Join(shop.Cards.Select(o => Offer(o.CardDefId.Value, o.Price, o.IsPurchased)))} " +
        $"relics {Join(shop.Relics.Select(o => Offer(o.RelicDefId.Value, o.Price, o.IsPurchased)))} " +
        $"items {Join((shop.Items ?? []).Select(o => Offer(o.ItemDefId.Value, o.Price, o.IsPurchased)))} " +
        $"removal {shop.CardRemovalPrice}{(shop.CardRemovalUsed ? "*" : string.Empty)} reroll {shop.RerollPrice}x{shop.RerollCount}");

    // A trailing '*' marks an offer already bought.
    private static string Offer(string id, int price, bool purchased) =>
        string.Create(CultureInfo.InvariantCulture, $"{id}:{price}{(purchased ? "*" : string.Empty)}");

    private static ulong DeckHash(IReadOnlyList<RunCardSnapshot> deck)
    {
        var hash = new Fnv1aHash();
        foreach (RunCardSnapshot card in deck)
        {
            hash.Add(string.Create(
                CultureInfo.InvariantCulture,
                $"{card.RunCardId}:{card.CardDefId}:{card.UpgradeLevel}:{card.EnchantmentId}:{Join(card.EquippedItemIds ?? [])}"));
        }

        return hash.Value;
    }

    private static string OrNothing<T>(T? id)
        where T : struct =>
        id.HasValue ? Convert.ToString(id.Value, CultureInfo.InvariantCulture) ?? Nothing : Nothing;

    private static string Join<T>(IEnumerable<T> values) =>
        string.Join(",", values.Select(v => Convert.ToString(v, CultureInfo.InvariantCulture)));
}
