using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Every snapshot that shows a card's cost (the deck, the battle hand and every offer) carries what the card costs at
/// its upgrade level, so a screen only formats it.
/// </summary>
public sealed class CardCostSnapshotTests
{
    private const ulong Seed = 0x5EED1001UL;

    private readonly JsonContentCatalog _catalog = TestHelpers.LoadRealCatalog();
    private readonly InMemoryRunRepository _repository = new();

    [Theory]
    [InlineData("card_railgunner", false, 3, 2, 0)]
    [InlineData("card_phase_step", false, 0, 0, 0)]
    [InlineData("card_astral_nova", true, 0, 0, 1)]
    public void TheDeckAndEveryOfferShowWhatACardCostsAtItsUpgradeLevel(
        string cardId, bool isXCost, int cost, int upgradedCost, int upgradedXBonus)
    {
        var card = new CardDefId(cardId);
        var unupgraded = new EnergyCostSnapshot(cost, isXCost, XBonus: 0);
        var upgraded = new EnergyCostSnapshot(upgradedCost, isXCost, upgradedXBonus);
        StartRun();
        TestHelpers.SaveEditedRun(_repository, m => m with
        {
            Deck = [.. m.Deck, new RunCardEntry(m.NextRunCardId, card), new RunCardEntry(m.NextRunCardId + 1, card, UpgradeLevel: 1)],
            NextRunCardId = m.NextRunCardId + 2,
            PendingReward = new BattleRewardState(10, [card, card], null, false, false, CardUpgradeLevels: [0, 1]),
            ActiveShop = new ShopState([new ShopCardOffer(0, card, 50, false), new ShopCardOffer(1, card, 50, false, UpgradeLevel: 1)], [], 60, false),
            ActiveArmory = new ArmoryRelayState([], [card], RequisitionUpgradeLevel: 1)
        });

        RunSnapshot snapshot = Resume().GetSnapshot();

        Assert.Equal(unupgraded, snapshot.Inventory.Deck[^2].Cost);
        Assert.Equal(new CardUpgradeSnapshot(CardInstance.UpgradedLevel, upgraded), snapshot.Inventory.Deck[^2].Upgrade);
        Assert.Equal(upgraded, snapshot.Inventory.Deck[^1].Cost);
        Assert.Null(snapshot.Inventory.Deck[^1].Upgrade);
        Assert.Equal([unupgraded, upgraded], snapshot.PhaseState.PendingReward!.CardChoices.Select(c => c.Cost));
        Assert.Equal([unupgraded, upgraded], snapshot.PhaseState.ActiveShop!.Cards.Select(c => c.Cost));
        Assert.Equal(upgraded, Assert.Single(snapshot.PhaseState.ActiveArmory!.RequisitionCards).Cost);
    }

    [Fact]
    public void AnUpgradedCardShowsNoUpgradeBecauseTheForgeRefusesIt()
    {
        StartRun();
        TestHelpers.SaveEditedRun(_repository, m => m with
        {
            Phase = RunPhase.ForgeCamp,
            Deck = [m.Deck[0] with { UpgradeLevel = CardInstance.UpgradedLevel }, .. m.Deck.Skip(1)]
        });
        RunSession forge = Resume();
        RunCardSnapshot upgraded = forge.GetSnapshot().Inventory.Deck[0];
        RunCardSnapshot unupgraded = forge.GetSnapshot().Inventory.Deck[1];

        Assert.Null(upgraded.Upgrade);
        Assert.Equal(RunOperationError.CardAlreadyUpgraded, forge.UseForgeUpgrade(upgraded.RunCardId).Error);

        Assert.Equal(RunOperationError.None, forge.UseForgeUpgrade(unupgraded.RunCardId).Error);
        RunCardSnapshot nowUpgraded = forge.GetSnapshot().Inventory.Deck.Single(c => c.RunCardId == unupgraded.RunCardId);
        Assert.Equal(unupgraded.Upgrade!.Cost, nowUpgraded.Cost);
        Assert.Equal(unupgraded.Upgrade.Level, nowUpgraded.UpgradeLevel);
        Assert.Null(nowUpgraded.Upgrade);
    }

    [Fact]
    public void AnUpgradedXCostCardShowsItsXBonusInTheBattleHand()
    {
        CardDefId xCard = XCostCard().Id;
        BattleSetupConfig setup = TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId) with
        {
            Deck = [.. Enumerable.Range(0, 8).Select(i => new BattleDeckCard(xCard, UpgradeLevel: i % 2, EnchantmentId: null, EquippedItemIds: []))]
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

    private CardDefinition XCostCard() =>
        _catalog.Cards.Values.Where(c => c.IsXCost).OrderBy(c => c.Id.Value, StringComparer.Ordinal).First();

    private RunSession StartRun() => RunSession.StartNewRun(
        new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed, BreachDepth: 0),
        _catalog,
        new BattleFactory(_catalog),
        _repository);

    private RunSession Resume()
    {
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(_catalog, new BattleFactory(_catalog), _repository);
        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        return resumed.Value;
    }
}
