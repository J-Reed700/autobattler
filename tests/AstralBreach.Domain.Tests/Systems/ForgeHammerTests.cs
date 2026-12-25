using System.Collections.Frozen;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class ForgeHammerTests
{
    private static readonly CardDefinition UnitCard = new(new CardDefId("c_unit"), "Unit", "Desc", FactionTag.Neutral, new CardCost(1),
        new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: AegisBulwarkId), Rarity: CardRarity.Common);
    private static readonly CardDefinition BannerCard = new(new CardDefId("c_banner"), "Banner", "Desc", FactionTag.Neutral, new CardCost(2),
        new CardPlay(CardType.Banner, CardTargetRule.EmptyDeployHex, DeployUnitDefId: AetherExtractorId), Rarity: CardRarity.Common);
    private static readonly CardDefinition OrderCard = new(new CardDefId("c_order"), "Order", "Desc", FactionTag.Neutral, new CardCost(1),
        new CardPlay(CardType.Order, CardTargetRule.None), Rarity: CardRarity.Common);

    private const FactionTag CommanderFaction = FactionTag.Aegis;

    private static readonly FrozenDictionary<CardDefId, CardDefinition> CardMap =
        ShelfFillers.With([UnitCard, BannerCard, OrderCard], CommanderFaction).ToFrozenDictionary(c => c.Id);

    [Fact]
    public void ADraftedUnitRewardCardEntersTheDeckUpgraded()
    {
        RunAggregate run = StartRun();

        // Claiming a Unit reward card enters deck with UpgradeLevel == 1.
        ClaimUnitReward(run);

        Assert.Equal(1, run.Deck[^1].UpgradeLevel);
    }

    [Fact]
    public void ABoughtOrderCardIsLeftUnupgraded()
    {
        RunAggregate run = RunAtVoidMarket();
        ShopCardOffer orderOffer = run.ActiveShop!.Cards.First(o => CardMap[o.CardDefId].Play.CardType == CardType.Order);

        Assert.Equal(RunOperationError.None, run.BuyShopCard(orderOffer.OfferIndex));

        Assert.Equal(0, run.Deck[^1].UpgradeLevel);
    }

    [Fact]
    public void ABoughtBannerCardEntersTheDeckUpgraded()
    {
        RunAggregate run = RunAtVoidMarket();
        ShopCardOffer bannerOffer = run.ActiveShop!.Cards.First(o => CardMap[o.CardDefId].Play.CardType == CardType.Banner);

        Assert.Equal(RunOperationError.None, run.BuyShopCard(bannerOffer.OfferIndex));

        Assert.Equal(1, run.Deck[^1].UpgradeLevel);
    }

    private static RunAggregate StartRun()
    {
        var forgeHammer = new RelicDefinition(
            new RelicDefId("forge_hammer"),
            "Forge Hammer",
            "Auto-upgrades newly drafted Unit and Banner cards.",
            Rarity: RelicRarity.Rare,
            Modifiers: new RelicPassiveModifiers(Run: new RelicRunModifiers(UpgradeDraftedUnits: true)), FactionTag: FactionTag.Neutral);

        var commander = new CommanderDefinition(
            new CommanderDefId("cmd_test"),
            0,
            CommanderUnitId,
            "Vaelis",
            CommanderFaction,
            new CommanderBlurb("Commander", "Desc"),
            new StartingKit(forgeHammer.Id, [UnitCard.Id, OrderCard.Id, UnitCard.Id, OrderCard.Id]));

        // A shrine on the way to the shop pays for both purchases, whatever a run starts with and a skirmish pays.
        var salvageCache = new AnomalyEventDefinition(
            new AnomalyEventDefId("evt_salvage_cache"), "Salvage Cache", "Desc", [new AnomalyChoiceDefinition("Take", "Taken.", new AnomalyResourceChange(SalvageDelta: 1000))]);
        MapNode[] nodes =
        [
            new MapNode(new MapNodeId(1), new MapNodePlacement(0, 0), MapNodeType.Skirmish, new EncounterDefId("enc_1"), null, [new MapNodeId(2)]),
            new MapNode(new MapNodeId(2), new MapNodePlacement(1, 0), MapNodeType.AnomalyShrine, null, salvageCache.Id, [new MapNodeId(3)]),
            new MapNode(new MapNodeId(3), new MapNodePlacement(2, 0), MapNodeType.VoidMarket, null, null, [])
        ];
        var map = new ActMap(1, nodes.Length, 1, nodes, nodes[^1].Id);

        TestContent content = TestContent.ForRun(commander, UnitDef(CommanderUnitId, UnitClass.Commander), [UnitCard, BannerCard, OrderCard], [forgeHammer], map)
            .WithStockedShelves(commander.FactionTag)
            .WithEvents([salvageCache]);
        return TestRuns.Start(commander, map, 777UL, content);
    }

    private static void ClaimUnitReward(RunAggregate run)
    {
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 90, TestRuns.NoCosmetics));
        CardDefId unitRewardChoice = run.PendingReward!.CardDraft.Choices.First(id => CardMap[id].Play.CardType == CardType.Unit);
        Assert.Equal(RunOperationError.None, run.ClaimRewardCard(unitRewardChoice));
    }

    private static RunAggregate RunAtVoidMarket()
    {
        RunAggregate run = StartRun();
        ClaimUnitReward(run);
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2)));
        Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(0));
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(3)));
        return run;
    }
}
