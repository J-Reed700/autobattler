using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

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
            $"{step:D3} | act {snapshot.Progress.ActNumber} | {snapshot.Phase} | node {DescribeNode(snapshot)} | " +
            $"hp {snapshot.Commander.CurrentHp}/{snapshot.Commander.MaxHp} | salvage {snapshot.Inventory.Salvage} | " +
            $"deck {snapshot.Inventory.Deck.Count} #{DeckHash(snapshot.Inventory.Deck):X16} | relics [{Join(snapshot.Inventory.Relics.Select(r => r.Id))}] | " +
            $"stash [{Join(snapshot.Inventory.ItemStash)}] | equipped [{Join(snapshot.Commander.EquippedItemIds)}] | " +
            $"offers {DescribeOffers(snapshot)} | -> {action}");
    }

    private static string DescribeNode(RunSnapshot snapshot)
    {
        if (!snapshot.Map.Route.CurrentNodeId.HasValue)
        {
            return Nothing;
        }

        MapNodeSnapshot node = snapshot.Map.GetNode(snapshot.Map.Route.CurrentNodeId.Value);
        return string.Create(CultureInfo.InvariantCulture, $"{node.Id.Value}:{node.NodeType}");
    }

    private static string DescribeOffers(RunSnapshot snapshot) => snapshot.Phase switch
    {
        RunPhase.MapNavigation => "reach " + Join(snapshot.Map.Route.ReachableNodeIds.Select(id => DescribeMapNode(snapshot.Map.GetNode(id)))),
        RunPhase.InBattle => DescribeEncounter(snapshot),
        RunPhase.BattleReward => DescribeReward(RunPhaseState.Require(snapshot.PhaseState.PendingReward, snapshot.Phase)),
        RunPhase.VoidMarket => DescribeShop(RunPhaseState.Require(snapshot.PhaseState.Stops.ActiveShop, snapshot.Phase)),
        RunPhase.AnomalyShrine => DescribeEvent(RunPhaseState.Require(snapshot.PhaseState.ActiveEvent, snapshot.Phase)),
        RunPhase.TreasureVault => DescribeVault(RunPhaseState.Require(snapshot.PhaseState.Stops.ActiveVault, snapshot.Phase)),
        RunPhase.ArmoryRelay => DescribeArmory(RunPhaseState.Require(snapshot.PhaseState.Stops.ActiveArmory, snapshot.Phase)),
        RunPhase.ActTransition => DescribeActTransition(RunPhaseState.Require(snapshot.PhaseState.PendingActTransition, snapshot.Phase)),
        _ => Nothing
    };

    private static string DescribeEncounter(RunSnapshot snapshot)
    {
        MapNodeId node = snapshot.Map.Route.CurrentNodeId
            ?? throw new InvalidOperationException($"Run is in phase {snapshot.Phase} but has no current node.");
        return "encounter " + snapshot.Map.GetNode(node).EncounterId;
    }

    private static string DescribeEvent(AnomalyEventDefinition anomaly) =>
        string.Create(CultureInfo.InvariantCulture, $"event {anomaly.Id} choices {anomaly.Choices.Count}");

    private static string DescribeVault(VaultCacheSnapshot vault) => string.Create(
        CultureInfo.InvariantCulture,
        $"item {OrNothing(vault.OfferedItemId)} relic {OrNothing(vault.OfferedRelicId)} salvage {vault.SalvageOffer}");

    private static string DescribeArmory(ArmoryRelaySnapshot armory) => string.Create(
        CultureInfo.InvariantCulture,
        $"gear {Join(armory.GearChoices)} cards {Join(armory.RequisitionCards.Select(c => c.CardDefId))} upgrade {Join(armory.RequisitionCards.Select(c => c.UpgradeLevel).Distinct())}");

    private static string DescribeActTransition(ActTransitionSnapshot transition) =>
        $"relics {Join(transition.RelicChoices)} claimed {OrNothing(transition.ClaimedRelicId)}";

    private static string DescribeMapNode(MapNodeSnapshot node) =>
        string.Create(CultureInfo.InvariantCulture, $"{node.Id.Value}:{node.NodeType}:{node.Threat.Modifier}");

    private static string DescribeReward(BattleRewardSnapshot reward) => string.Create(
        CultureInfo.InvariantCulture,
        $"salvage {reward.SalvageReward} cards {Join(reward.CardChoices.Select(c => c.CardDefId))} " +
        $"upgrades {Join(reward.CardChoices.Select(c => c.UpgradeLevel))} " +
        $"relic {OrNothing(reward.MajorSpoils.Relic?.Id)} item {OrNothing(reward.MajorSpoils.Item?.Id)} " +
        $"cosmetic {OrNothing(reward.Cosmetic)} both {reward.MajorSpoils.AllowBoth}");

    private static string DescribeShop(ShopSnapshot shop) => string.Create(
        CultureInfo.InvariantCulture,
        $"cards {Join(shop.Cards.Select(o => Offer(o.Card.CardDefId.Value, o.Price.Amount, o.IsPurchased)))} " +
        $"relics {Join(shop.Relics.Select(o => Offer(o.RelicDefId.Value, o.Price.Amount, o.IsPurchased)))} " +
        $"items {Join(shop.Items.Select(o => Offer(o.ItemDefId.Value, o.Price.Amount, o.IsPurchased)))} " +
        $"removal {shop.CardRemoval.Price.Amount}{(shop.CardRemoval.Used ? "*" : string.Empty)} reroll {shop.RerollPrice.Amount}x{shop.RerollCount}");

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
                $"{card.RunCardId}:{card.Definition.Id}:{card.Loadout.UpgradeLevel}:{card.Loadout.Enchantment?.Id}:{Join(card.Loadout.Gear.EquippedItemIds)}"));
        }

        return hash.Value;
    }

    private static string OrNothing<T>(T? id)
        where T : struct =>
        id.HasValue ? Convert.ToString(id.Value, CultureInfo.InvariantCulture) ?? Nothing : Nothing;

    private static string Join<T>(IEnumerable<T> values) =>
        string.Join(",", values.Select(v => Convert.ToString(v, CultureInfo.InvariantCulture)));
}
