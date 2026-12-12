using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Deck.DeckSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class ArmoryPageMapperTests
{
    private readonly DeckSamples _samples = new(ShippedContent.Catalog);

    [Fact]
    public void TheCommanderShowsItsPortraitNameSlotsAndGear()
    {
        RunSnapshot run = CommanderCarrying(_samples.Run(Inventory([], [], [])), _samples.Fang.Id);
        CommanderDefinition commander = _samples.Commander;

        ArmoryCommanderModel panel = ArmoryPageMapper.Map(Shown(_samples.Source(run))).Commander;

        Assert.Equal(commander.UnitDefId, panel.Portrait);
        Assert.Equal($"{commander.Name}  —  {commander.Blurb.Title}", panel.Name);
        Assert.Equal("COMMANDER SLOTS  1 / 2", panel.Slots);
        Assert.Equal([_samples.Fang.Id], panel.Mounted.Select(module => module.Item));
        Assert.Null(panel.Offer);
    }

    [Fact]
    public void TheArmedModuleIsOfferedToTheCommanderWhileItHasAFreeSlot()
    {
        RunSnapshot run = _samples.Run(Inventory([], [_samples.Fang.Id], []));
        DeckViewerState state = Shown(_samples.Source(run));
        state.Selection.Toggle(new StashPick(_samples.Fang.Id, 0));
        Assert.Equal(
            new MountOfferModel(_samples.Fang.Id, $"Equip {_samples.Fang.Name} onto {_samples.Commander.Name}\n{_samples.Fang.Description}"),
            ArmoryPageMapper.Map(state).Commander.Offer);

        state.Show(_samples.Source(CommanderCarrying(run, _samples.Injector.Id, _samples.Injector.Id)));

        Assert.Null(ArmoryPageMapper.Map(state).Commander.Offer);
    }

    [Fact]
    public void TheStashShowsEachModuleInItsPlaceAndWhichIsArmed()
    {
        RunSnapshot run = _samples.Run(Inventory([], [_samples.Fang.Id, _samples.Fang.Id], []));
        DeckViewerState state = Shown(_samples.Source(run));
        state.Selection.Toggle(new StashPick(_samples.Fang.Id, 1));

        ArmoryStashModel stash = ArmoryPageMapper.Map(state).Stash;

        Assert.Equal("CYBERNETIC GEAR STASH  (2)", stash.Title);
        Assert.Equal("SELECT AN ELIGIBLE TARGET SLOT BELOW OR IN THE DECK TAB", stash.Hint);
        Assert.True(stash.Armed);
        Assert.Equal(
            [
                new StashModuleModel(new StashPick(_samples.Fang.Id, 0), ItemRarity.Common, "COMMON MODULE", "Vampiric Fang", _samples.Fang.Description, "+8 ATK · +28% LEECH", Armed: false),
                new StashModuleModel(new StashPick(_samples.Fang.Id, 1), ItemRarity.Common, "COMMON MODULE", "Vampiric Fang", _samples.Fang.Description, "+8 ATK · +28% LEECH", Armed: true)
            ],
            stash.Modules);
    }

    [Fact]
    public void WithNothingArmedTheStashAsksForAModule()
    {
        ArmoryStashModel stash = ArmoryPageMapper.Map(Shown(_samples.Source(_samples.Run(Inventory([], [], []))))).Stash;

        Assert.Equal(("CYBERNETIC GEAR STASH  (0)", "SELECT AN ITEM MODULE TO MOUNT ON COMMANDER, UNIT, OR BANNER"), (stash.Title, stash.Hint));
        Assert.False(stash.Armed);
        Assert.Empty(stash.Modules);
    }

    [Fact]
    public void AStashModuleTheCatalogLacksStopsTheArmory()
    {
        RunSnapshot run = _samples.Run(Inventory([], [new ItemDefId("item_not_in_the_catalog")], []));

        Assert.Throws<KeyNotFoundException>(() => ArmoryPageMapper.Map(Shown(_samples.Source(run))));
    }

    [Fact]
    public void OnlyTheCardsThatCanCarryGearGetARowWithTheirTypeAndSlots()
    {
        RunSnapshot run = _samples.Run(Inventory(
            [
                _samples.Catalog.DeckCard(1, _samples.Unit),
                _samples.Catalog.DeckCard(2, _samples.RareOrder),
                Carrying(_samples.Catalog.DeckCard(3, _samples.Banner), _samples.Fang.Id)
            ],
            [],
            []));

        ArmoryDeployablesModel deployables = Assert.IsType<ArmoryDeployablesModel>(ArmoryPageMapper.Map(Shown(_samples.Source(run))).Deployables);

        Assert.Equal("UNIT & BANNER GEAR SLOTS  (2 DEPLOYABLES)", deployables.Title);
        Assert.Equal(
            [(CardType.Unit, "Astral Railgunner", 1, "UNIT  ·  SLOTS 0/2"), (CardType.Banner, "Mana Relay", 3, "BANNER  ·  SLOTS 1/2")],
            deployables.Rows.Select(row => (row.Type, row.Name, row.Gear.RunCardId.Value, row.Gear.Header)));
    }

    [Fact]
    public void AnAscendedUnitsRowCarriesItsStarsBeforeItsSlots()
    {
        RunSnapshot run = _samples.Run(Inventory([_samples.Catalog.DeckCard(1, _samples.Unit).Ascended(PromotionTiers.Apex)], [], []));

        ArmoryTargetRowModel row = Assert.Single(ArmoryPageMapper.Map(Shown(_samples.Source(run))).Deployables!.Rows);

        Assert.Equal($"{CardStartingTierText.WithBadge("UNIT", PromotionTiers.Apex)}  ·  SLOTS 0/2", row.Gear.Header);
    }

    [Fact]
    public void ADeckWithNoCardThatCanCarryGearHasNoRows()
    {
        RunSnapshot run = _samples.Run(Inventory([_samples.Catalog.DeckCard(2, _samples.RareOrder), _samples.Catalog.DeckCard(4, _samples.Augment)], [], []));

        Assert.Null(ArmoryPageMapper.Map(Shown(_samples.Source(run))).Deployables);
    }

    [Fact]
    public void ARowIsOfferedTheArmedModuleWhileItsCardHasAFreeSlot()
    {
        RunSnapshot run = _samples.Run(Inventory(
            [_samples.Catalog.DeckCard(1, _samples.Unit), Carrying(_samples.Catalog.DeckCard(3, _samples.Banner), _samples.Fang.Id, _samples.Fang.Id)],
            [_samples.Injector.Id],
            []));
        DeckViewerState state = Shown(_samples.Source(run));
        state.Selection.Toggle(new StashPick(_samples.Injector.Id, 0));

        IReadOnlyList<ArmoryTargetRowModel> rows = ArmoryPageMapper.Map(state).Deployables!.Rows;

        Assert.Equal(
            new MountOfferModel(_samples.Injector.Id, $"Equip {_samples.Injector.Name} onto Astral Railgunner\n{_samples.Injector.Description}"),
            rows[0].Gear.Offer);
        Assert.Null(rows[1].Gear.Offer);
    }
}
