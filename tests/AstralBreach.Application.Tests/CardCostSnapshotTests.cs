using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Every snapshot that shows a card's cost (the deck, the battle hand and every offer) carries what the card costs at
/// its upgrade level, so a screen only formats it.
/// </summary>
public sealed class CardCostSnapshotTests
{
    private const ulong Seed = 0x5EED1001UL;

    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;
    private readonly InMemoryRunRepository _repository = new();

    [Theory]
    [InlineData(6, false)]
    [InlineData(5, false)]
    [InlineData(7, true)]
    public void ACardPaidInHealthIsPayableOnlyWhileTheCommanderKeepsSomeAfterPayingIt(int commanderHp, bool canPay)
    {
        // Symbiotic Surge costs the commander 6 health.
        BattleSetupConfig setup = TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck([new CardDefId("card_dark_pact")]) with
        {
            Commander = new BattleCommanderSetup(TestHelpers.CommanderVaelisId, commanderHp, commanderHp, EquippedItemIds: []),
        };

        CardSnapshot pact = TestHelpers.CreateBattle(_catalog, setup).GetSnapshot().Deck.Hand.Single();

        Assert.Equal(canPay, pact.Cost.CanPayHealthCost);
        Assert.Equal(canPay, pact.Cost.IsAffordable);
        Assert.Equal(canPay ? BattleCommandError.None : BattleCommandError.CommanderHpTooLow, pact.Cost.Refusal);
    }

    [Theory]
    [InlineData("card_arc_sentinel", false, 3, 2, 0)]
    [InlineData("card_aether_surge", false, 0, 0, 0)]
    [InlineData("card_astral_nova", true, 0, 0, 1)]
    public void TheDeckAndEveryOfferShowWhatACardCostsAtItsUpgradeLevel(
        string cardId, bool isXCost, int cost, int upgradedCost, int upgradedXBonus)
    {
        var card = new CardDefId(cardId);
        var unupgraded = new EnergyCostSnapshot(cost, isXCost, XBonus: 0);
        var upgraded = new EnergyCostSnapshot(upgradedCost, isXCost, upgradedXBonus)
        {
            IsBelowPrintedCost = !isXCost && upgradedCost < cost
        };

        RunSnapshot deck = ResumedWithBothLevelsInTheDeck(card);
        RunSnapshot reward = ResumedOnARewardOfferingBothLevels(card);
        RunSnapshot shop = ResumedInAVoidMarketOfferingBothLevels(card);
        RunSnapshot armory = ResumedInAnArmoryRequisitioningTheUpgrade(card);

        Assert.Equal(unupgraded, deck.Inventory.Deck[^2].Cost);
        Assert.Equal(new CardUpgradeSnapshot(CardUpgradeLevel.Upgraded, upgraded), deck.Inventory.Deck[^2].Forge.Upgrade);
        Assert.Equal(upgraded, deck.Inventory.Deck[^1].Cost);
        Assert.Null(deck.Inventory.Deck[^1].Forge.Upgrade);
        Assert.Equal([unupgraded, upgraded], reward.PhaseState.PendingReward!.CardChoices.Select(c => c.Cost));
        Assert.Equal([unupgraded, upgraded], shop.PhaseState.Stops.ActiveShop!.Cards.Select(c => c.Card.Cost));
        Assert.Equal(upgraded, Assert.Single(armory.PhaseState.Stops.ActiveArmory!.RequisitionCards).Cost);
    }

    [Fact]
    public void AnArmoryOffersItsCardsAtTheStartingTierTheyJoinTheDeckAt()
    {
        RunSnapshot armory = ResumedInAnArmoryRequisitioningTheUpgrade(new CardDefId("card_arc_sentinel"), PromotionTiers.Veteran);

        Assert.Equal(PromotionTiers.Veteran, Assert.Single(armory.PhaseState.Stops.ActiveArmory!.RequisitionCards).StartingTier);
    }

    [Fact]
    public void AnUpgradedCardShowsNoUpgradeBecauseTheForgeRefusesIt()
    {
        StartRun();
        TestHelpers.SaveRunEnteringRoom(_repository, MapNodeType.ForgeCamp, (m, _) => m with
        {
            Position = m.Position with
            {
                Phase = RunPhase.ForgeCamp,
                Room = m.Position.Room with { Stops = m.Position.Room.Stops with { Forge = ForgeCamps.Offering(ForgeAscensionTributeKind.AstralBullion) } },
            },
            Deck = m.Deck with { Cards = [m.Deck.Cards[0] with { UpgradeLevel = CardUpgradeLevel.Upgraded }, .. m.Deck.Cards.Skip(1)] },
        });
        RunSession forge = Resume();
        RunCardSnapshot upgraded = forge.GetSnapshot().Inventory.Deck[0];
        RunCardSnapshot unupgraded = forge.GetSnapshot().Inventory.Deck[1];

        Assert.Null(upgraded.Forge.Upgrade);
        Assert.Equal(RunOperationError.CardAlreadyUpgraded, forge.UseForgeUpgrade(upgraded.RunCardId).Error);

        Assert.Equal(RunOperationError.None, forge.UseForgeUpgrade(unupgraded.RunCardId).Error);
        RunCardSnapshot nowUpgraded = forge.GetSnapshot().Inventory.Deck.Single(c => c.RunCardId == unupgraded.RunCardId);
        Assert.Equal(unupgraded.Forge.Upgrade!.Cost, nowUpgraded.Cost);
        Assert.Equal(unupgraded.Forge.Upgrade.Level, nowUpgraded.Loadout.UpgradeLevel);
        Assert.Null(nowUpgraded.Forge.Upgrade);
    }

    [Fact]
    public void AnUpgradedXCostCardShowsItsXBonusInTheBattleHand()
    {
        CardDefId xCard = XCostCard().Id;
        BattleSetupConfig setup = TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId) with
        {
            Deck = [.. Enumerable.Range(0, 8).Select(i => new BattleDeckCard(xCard, UpgradeLevel: i % 2, PromotionTiers.Base, EnchantmentId: null, EquippedItemIds: []))]
        };

        IReadOnlyList<CardSnapshot> hand = TestHelpers.CreateBattle(_catalog, setup).GetSnapshot().Deck.Hand;

        Assert.Contains(hand, card => card.Loadout.UpgradeLevel == 0);
        Assert.Contains(hand, card => card.Loadout.UpgradeLevel == 1);
        Assert.All(hand, card =>
        {
            Assert.True(card.Cost.Energy.IsXCost);
            Assert.Equal(card.Loadout.UpgradeLevel, card.Cost.Energy.XBonus);
        });
    }

    // Each room's offers are only held while the run is in that room, so each is resumed from a run of its own.
    private RunSnapshot ResumedWithBothLevelsInTheDeck(CardDefId card)
    {
        StartRun();
        TestHelpers.SaveEditedRun(_repository, m => m with
        {
            Deck = new RunDeck(
                [
                    .. m.Deck.Cards,
                    RunCardEntry.Joining(m.Deck.NextRunCardId, card, upgradeLevel: 0),
                    RunCardEntry.Joining(m.Deck.NextRunCardId.Next(), card, upgradeLevel: 1),
                ],
                NextRunCardId: m.Deck.NextRunCardId.Next().Next()),
        });
        return Resume().GetSnapshot();
    }

    private RunSnapshot ResumedOnARewardOfferingBothLevels(CardDefId card)
    {
        StartRun();
        TestHelpers.SaveRunEnteringRoom(_repository, MapNodeType.Skirmish, (m, room) => m with
        {
            Position = m.Position with
            {
                Phase = RunPhase.BattleReward,
                Room = m.Position.Room with
                {
                    PendingReward = new BattleRewardState(
                        10,
                        new CardDraft([card, card], UpgradeLevels: [0, 1], StartingTiers: [PromotionTiers.Base, PromotionTiers.Base], Claimed: false),
                        new MajorSpoils(Relic: null, RelicClaimed: false, Item: null, ItemClaimed: false, AllowBoth: room.IsApex),
                        CosmeticReward: null),
                },
            },
        });
        return Resume().GetSnapshot();
    }

    private RunSnapshot ResumedInAVoidMarketOfferingBothLevels(CardDefId card)
    {
        StartRun();
        TestHelpers.SaveRunEnteringRoom(_repository, MapNodeType.VoidMarket, (m, _) => m with
        {
            Position = m.Position with
            {
                Phase = RunPhase.VoidMarket,
                Room = m.Position.Room with
                {
                    Stops = m.Position.Room.Stops with
                    {
                        Shop = new ShopState(
                            [new ShopCardOffer(0, card, 50, IsPurchased: false, IsExotic: false, UpgradeLevel: 0, PromotionTiers.Base), new ShopCardOffer(1, card, 50, IsPurchased: false, IsExotic: false, UpgradeLevel: 1, PromotionTiers.Base)],
                            [],
                            ShopPricing.CardRemovalBasePrice,
                            CardRemovalUsed: false,
                            [],
                            ShopPricing.RerollBasePrice,
                            RerollCount: 0),
                    },
                },
            },
        });
        return Resume().GetSnapshot();
    }

    private RunSnapshot ResumedInAnArmoryRequisitioningTheUpgrade(CardDefId card, int startingTier = PromotionTiers.Base)
    {
        StartRun();
        TestHelpers.SaveRunEnteringRoom(_repository, MapNodeType.ArmoryRelay, (m, _) => m with
        {
            Position = m.Position with
            {
                Phase = RunPhase.ArmoryRelay,
                Room = m.Position.Room with
                {
                    Stops = m.Position.Room.Stops with
                    {
                        Armory = new ArmoryRelayState([], [card], RequisitionUpgradeLevel: 1, [startingTier]),
                    },
                },
            },
        });
        return Resume().GetSnapshot();
    }

    private CardDefinition XCostCard() =>
        _catalog.Cards.Values.Where(c => c.Cost.IsXCost).OrderBy(c => c.Id.Value, StringComparer.Ordinal).First();

    private RunSession StartRun() => TestHelpers.StartRun(
        new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed, BreachDepth: 0),
        _catalog,
        new BattleFactory(_catalog),
        _repository);

    private RunSession Resume()
    {
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(_catalog, new BattleFactory(_catalog), _repository, TestHelpers.NewPlayer(_catalog));
        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        return resumed.Value;
    }
}
