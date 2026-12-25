using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;
using static AstralBreach.Domain.Tests.Run.EdgeCaseRun;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// Cases of the run's rules that the game's own play never or seldom reaches. The session checks a command's room before
/// the run does, so the run's own guards for it are pinned here, as are the refusals whose order only a thin deck, a
/// thin relic pool or an unknown enchantment or item shows; the vault's upgrade with no card left to upgrade, the card reward's
/// type diversity on a thin pool and a shrine granting both a relic and an item are reached only by long or unlucky runs.
/// </summary>
public sealed class RunAggregateEdgeCaseTests
{
    private static readonly ItemDefId DefinedItemId = new("item_plating");
    private static readonly ItemDefId UnknownItemId = new("item_unknown");

    [Fact]
    public void CommandsOutsideTheirRoomAreTheWrongPhaseBeforeAnyOtherCheck()
    {
        ActMap map = MapOf(1, MapNodeType.Skirmish);
        RunAggregate run = Start(map, ContentFor(map, Cards));

        Assert.Equal(RunOperationError.WrongPhase, run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));
        Assert.Equal(RunOperationError.WrongPhase, run.CompleteBattle(BattleOutcome.InProgress, 50, NoCosmetics));
        Assert.Equal(RunOperationError.WrongPhase, run.AdvanceToNextAct(MapOf(2, MapNodeType.Skirmish)));
        Assert.Equal(RunOperationError.WrongPhase, run.AdvanceToNextAct(MapOf(3, MapNodeType.Skirmish)));
        Assert.Equal(RunOperationError.WrongPhase, run.ResolveAnomalyChoice(0));

        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Equal(1, run.ActNumber);
        Assert.Equal(0, run.BattlesWon);
        Assert.Equal(run.MaxHp, run.CurrentHp);
    }

    [Fact]
    public void SettingModeIsRefusedOnceTheRunIsOver()
    {
        ActMap map = MapOf(1, MapNodeType.Skirmish);
        RunAggregate run = Start(map, ContentFor(map, Cards));
        Assert.Equal(RunOperationError.None, run.SelectNode(map.Nodes[0].Id));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Defeat, 0, NoCosmetics));
        Assert.Equal(RunPhase.Defeat, run.Phase);

        Assert.Equal(RunOperationError.WrongPhase, run.SetMode(BattleModeKind.RealtimeBlitz));
        Assert.Equal(BattleModeKind.TacticalClash, run.Mode);
    }

    [Fact]
    public void SelectingANodeWhoseTypeLeadsToNoRoomThrows()
    {
        const MapNodeType undefinedType = (MapNodeType)99;
        ActMap map = MapOf(1, undefinedType);
        RunAggregate run = Start(map, ContentFor(map, Cards));

        ArgumentOutOfRangeException thrown = Assert.Throws<ArgumentOutOfRangeException>(() => run.SelectNode(FirstRoomId));

        Assert.Equal(undefinedType, thrown.ActualValue);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Null(run.CurrentNodeId);
    }

    [Fact]
    public void SelectingAShrineThatNamesNoEventThrows()
    {
        ActMap map = MapOf(1, MapNodeType.AnomalyShrine);
        RunAggregate run = Start(map, ContentFor(map, Cards));

        Assert.Throws<ArgumentException>(() => run.SelectNode(FirstRoomId));

        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Null(run.CurrentNodeId);
        Assert.Null(run.ActiveEventId);
    }

    [Fact]
    public void AnEnchantmentTheContentDoesNotDefineIsRefusedBeforeTheRoomIsChecked()
    {
        ActMap map = MapOf(1, MapNodeType.ForgeCamp);
        var reactive = new EnchantmentDefId("ench_reactive");
        var unknown = new EnchantmentDefId("ench_unknown");
        RunAggregate run = Start(map, ContentFor(map, Cards) with
        {
            Enchantments = new Dictionary<EnchantmentDefId, CardEnchantmentDefinition> { [reactive] = new(reactive, "Reactive", "Test.") }
        });
        RunCardId unitCard = run.Deck.First(static card => card.CardDefId == UnitCardId).RunCardId;

        Assert.Equal(RunOperationError.UnknownEnchantment, run.UseForgeEnchant(unitCard, unknown));
        Assert.Equal(RunOperationError.WrongPhase, run.UseForgeEnchant(unitCard, reactive));
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));
        Assert.Equal(RunOperationError.UnknownEnchantment, run.UseForgeEnchant(unitCard, unknown));
        Assert.Equal(RunPhase.ForgeCamp, run.Phase);
        Assert.All(run.Deck, static card => Assert.Null(card.EnchantmentId));

        Assert.Equal(RunOperationError.None, run.UseForgeEnchant(unitCard, reactive));
        Assert.Equal(reactive, run.Deck.Single(card => card.RunCardId == unitCard).EnchantmentId);
    }

    [Fact]
    public void EquippingACardWithAnItemTheContentDoesNotDefineIsRefusedAsUnknownBeforeAnythingElse()
    {
        RunAggregate run = StartDefiningAnItem();
        RunCardId unitCard = run.Deck.First(static card => card.CardDefId == UnitCardId).RunCardId;

        Assert.Equal(RunOperationError.ItemNotInStash, run.EquipItemOnCard(unitCard, DefinedItemId));
        Assert.Equal(RunOperationError.UnknownItem, run.EquipItemOnCard(unitCard, UnknownItemId));
        Assert.Equal(RunOperationError.UnknownItem, run.EquipItemOnCard(new RunCardId(int.MaxValue), UnknownItemId));
        Assert.All(run.Deck, static card => Assert.Empty(card.EquippedItemIds));
    }

    [Fact]
    public void EquippingTheCommanderWithAnItemTheContentDoesNotDefineIsRefusedAsUnknownBeforeAnythingElse()
    {
        RunAggregate run = StartDefiningAnItem();

        Assert.Equal(RunOperationError.ItemNotInStash, run.EquipItemOnCommander(DefinedItemId));
        Assert.Equal(RunOperationError.UnknownItem, run.EquipItemOnCommander(UnknownItemId));
        Assert.Empty(run.CommanderEquippedItemIds);
    }

    [Fact]
    public void RemovingACardFromADeckAtItsMinimumIsRefusedForTheDeckBeforeTheSalvage()
    {
        RunMemento broke = RestoreFixture.AtShop().WithResources(static resources => resources with { Salvage = 0 });
        RunAggregate atMinimum = RestoreFixture.Restore(
            broke.WithDeck(static deck => deck with { Cards = [.. deck.Cards.Take(RunDeck.MinimumSize)] }), RestoreFixture.Map);
        RunAggregate oneAbove = RestoreFixture.Restore(
            broke.WithDeck(static deck => deck with { Cards = [.. deck.Cards.Take(RunDeck.MinimumSize + 1)] }), RestoreFixture.Map);

        Assert.Equal(RunOperationError.DeckAtMinimumSize, atMinimum.RemoveCardAtShop(atMinimum.Deck[0].RunCardId));
        Assert.Equal(RunOperationError.InsufficientSalvage, oneAbove.RemoveCardAtShop(oneAbove.Deck[0].RunCardId));

        Assert.Equal(RunDeck.MinimumSize, atMinimum.Deck.Count);
        Assert.Equal(RunDeck.MinimumSize + 1, oneAbove.Deck.Count);
    }

    [Fact]
    public void ABattleRewardFromContentWithTooFewCardsOfTheFactionIsRefused()
    {
        ActMap map = MapOf(1, MapNodeType.Skirmish);
        RunAggregate run = Start(map, ContentFor(map, Cards));
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));

        Assert.Throws<InvalidOperationException>(() => run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void ARerollWithTooFewRelicsLeftMakesUpTheOfferFromTheRelicsJustOfferedNeverTheFreshOneTwice(ulong seed)
    {
        // Three relics to sell and two offered: the one fresh relic fills the first slot, and the second is one of the
        // two just offered.
        RelicDefinition[] relics = [.. Relics, CommonRelic("relic_a"), CommonRelic("relic_b"), CommonRelic("relic_c")];
        ActMap map = MapOf(1, MapNodeType.VoidMarket);
        RunAggregate run = Start(map, TestContent.ForRun(Commander, CommanderUnit, Cards, relics, map).WithStockedShelves(Commander.FactionTag), seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));
        RelicDefId[] offered = [.. run.ActiveShop!.Relics.Select(static offer => offer.RelicDefId)];
        RelicDefId leftOver = relics.Select(static relic => relic.Id).Except([StarterRelicId, .. offered]).Single();

        Assert.Equal(RunOperationError.None, run.RerollShop());

        RelicDefId[] rerolled = [.. run.ActiveShop!.Relics.Select(static offer => offer.RelicDefId)];
        Assert.Equal(2, rerolled.Length);
        Assert.Equal(leftOver, rerolled[0]);
        Assert.Contains(rerolled[1], offered);
    }

    [Theory]
    [MemberData(nameof(StepCounters))]
    public void AShrineChoiceGrantingARelicAndAnItemDrawsTheRelicBeforeTheItem(int stepCounter)
    {
        // Drawn first, the relic is the one the same step grants when the choice grants a relic alone.
        RunMemento atShrine = RestoreFixture.AtShrine().WithProgress(progress => progress with { StepCounter = stepCounter });
        var both = new AnomalyChoiceDefinition("Both", "Both.", Loadout: new AnomalyLoadoutChange(GrantRandomRelic: true, GrantRandomItem: true));
        var relicOnly = new AnomalyChoiceDefinition("Relic", "Relic.", Loadout: new AnomalyLoadoutChange(GrantRandomRelic: true));
        TestContent content = RestoreContent.For(RestoreFixture.Map)
            .WithEvents([new AnomalyEventDefinition(atShrine.Position.Room.ActiveEventId!.Value, "Altar", "An altar.", [both, relicOnly])]);
        RunAggregate grantingBoth = RunAggregate.FromMemento(atShrine, RestoreFixture.Map, content);
        RunAggregate grantingTheRelic = RunAggregate.FromMemento(atShrine, RestoreFixture.Map, content);

        Assert.Equal(RunOperationError.None, grantingBoth.ResolveAnomalyChoice(0));
        Assert.Equal(RunOperationError.None, grantingTheRelic.ResolveAnomalyChoice(1));

        Assert.Equal(atShrine.Loadout.Relics.Length + 1, grantingBoth.Relics.Count);
        Assert.Equal(grantingTheRelic.Relics[^1], grantingBoth.Relics[^1]);
        Assert.Equal(atShrine.Loadout.ItemStash.Length + 1, grantingBoth.ItemStash.Count);
    }

    [Fact]
    public void VaultSalvageWithEveryCardUpgradedPaysAndUpgradesNothing()
    {
        RunMemento upgraded = RestoreFixture.AtVault().WithDeck(static deck => deck with
        {
            Cards = [.. deck.Cards.Select(static card => card with { UpgradeLevel = CardUpgradeLevel.Upgraded })],
        });
        RunAggregate run = RestoreFixture.Restore(upgraded, RestoreFixture.Map);
        int salvage = run.Salvage;
        int offer = run.ActiveVault!.SalvageOffer;

        Assert.Equal(RunOperationError.None, run.ClaimVaultSalvageCache());

        Assert.Equal(salvage + offer, run.Salvage);
        Assert.All(run.Deck, static card => Assert.Equal(CardUpgradeLevel.Upgraded, card.UpgradeLevel));
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }

    [Theory]
    [InlineData(0x1UL)]
    [InlineData(0x2UL)]
    [InlineData(0x3UL)]
    [InlineData(0x4UL)]
    [InlineData(0x5UL)]
    [InlineData(0x6UL)]
    public void ACardRewardNeverOffersThreeUnitsWhileAnOrderIsLeftInAnyRarity(ulong seed)
    {
        // Three common units and one rare order: whenever the first two picks are units, the third rarity's bucket
        // holds only a unit, so the order must come from the diverse pool's fallback.
        CardDefinition[] pool =
        [
            .. Cards,
            UnitCard("card_unit_a"),
            UnitCard("card_unit_b"),
            UnitCard("card_unit_c"),
            OrderCard("card_order_rare", CardRarity.Rare),
        ];
        ActMap map = MapOf(1, MapNodeType.Skirmish);
        RunAggregate run = Start(map, ContentFor(map, pool), seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));

        IReadOnlyList<CardDefId> offered = run.PendingReward!.CardDraft.Choices;
        Assert.Equal(3, offered.Count);
        Assert.Contains(offered, id => pool.Single(card => card.Id == id).Play.CardType != CardType.Unit);
    }

    public static TheoryData<ulong> Seeds() => new(Enumerable.Range(1, 16).Select(static seed => (ulong)seed));

    public static TheoryData<int> StepCounters() => new(Enumerable.Range(0, 16));

    private static RelicDefinition CommonRelic(string id) =>
        new(new RelicDefId(id), id, "Common", Rarity: RelicRarity.Common, FactionTag: FactionTag.Aegis);

    /// <summary>A run whose content defines <see cref="DefinedItemId"/>, a rare, so the run starts holding no item, but not <see cref="UnknownItemId"/>.</summary>
    private static RunAggregate StartDefiningAnItem()
    {
        ActMap map = MapOf(1, MapNodeType.ForgeCamp);
        RunAggregate run = Start(map, ContentFor(map, Cards) with
        {
            Items = new Dictionary<ItemDefId, ItemDefinition> { [DefinedItemId] = new(DefinedItemId, "Plating", "Test.", ItemRarity.Rare) }
        });
        Assert.Empty(run.ItemStash);
        return run;
    }
}
