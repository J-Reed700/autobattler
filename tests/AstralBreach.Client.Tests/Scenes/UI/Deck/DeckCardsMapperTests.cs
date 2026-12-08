using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Deck.DeckSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class DeckCardsMapperTests
{
    private readonly DeckSamples _samples = new(ShippedContent.Catalog);

    [Fact]
    public void EachFilterShowsTheCardsItAdmitsInTheDecksOrder()
    {
        RunSnapshot run = _samples.Run(Inventory(
            [
                _samples.Catalog.DeckCard(1, _samples.Augment),
                _samples.Catalog.DeckCard(2, _samples.Unit),
                _samples.Catalog.DeckCard(3, _samples.Banner),
                _samples.Catalog.DeckCard(4, _samples.RareOrder),
                _samples.Catalog.DeckCard(5, _samples.Unit)
            ],
            [],
            []));

        Assert.Equal(
            [
                (DeckFilter.All, "Shield Reflect, Astral Railgunner, Mana Relay, Orbital Lance, Astral Railgunner"),
                (DeckFilter.Unit, "Astral Railgunner, Astral Railgunner"),
                (DeckFilter.Banner, "Mana Relay"),
                (DeckFilter.Order, "Orbital Lance"),
                (DeckFilter.Augment, "Shield Reflect")
            ],
            Enum.GetValues<DeckFilter>().Select(filter => (filter, NamesShown(run, filter))));
    }

    [Fact]
    public void AnOrdersTileShowsItsCostBadgesBannerArtNameAndDescription()
    {
        DeckCardTileModel tile = Single(_samples.Catalog.DeckCard(3, _samples.RareOrder));

        Assert.Equal(new DeckCardLook(CardType.Order, CardRarity.Rare, IsHero: false), tile.Look);
        Assert.Equal(new DeckCardBadges("1", "ORDER", "RARE", Upgrade: null), tile.Badges);
        Assert.Equal(
            new DeckCardArtModel(new CardArtSubject(CardType.Order, null, "Orbital Lance", _samples.RareOrder.Description, PromotionStage.Base), Unit: null),
            tile.Art);
        Assert.Equal(("Orbital Lance", _samples.RareOrder.Description), (tile.Name, tile.Description));
        Assert.Null(tile.Enchantment);
        Assert.Null(tile.Gear);
    }

    [Fact]
    public void ACommonCardShowsItsRarityBadgeAsEveryOtherScreenDoes() =>
        Assert.Equal(
            BadgeText.ForCardRarity(_samples.Augment.Rarity),
            Single(_samples.Catalog.DeckCard(4, _samples.Augment)).Badges.Rarity);

    [Fact]
    public void AUnitsTileShowsTheUnitItDeploysWithItsStatsAtTheCardsUpgradeLevel()
    {
        RunCardSnapshot printed = _samples.Catalog.DeckCard(1, _samples.Unit);
        RunCardSnapshot upgraded = printed with { Loadout = printed.Loadout with { UpgradeLevel = 1 } };
        UnitDefId deployed = _samples.Unit.Play.DeployUnitDefId!.Value;
        UnitStats stats = _samples.Catalog.GetUnit(deployed).BaseStats.WithCardUpgradeBonus(1);

        DeckCardTileModel tile = Single(upgraded);

        Assert.Equal(
            new DeckCardArtModel(
                Banner: null,
                new DeckUnitInsetModel(
                    deployed,
                    PromotionStage.Base,
                    new DeckUnitStatsModel(
                        $"HP {stats.MaxHp}  ·  ATK {stats.Offense.Attack}",
                        $"FLX {stats.Offense.Flux}  ·  ARM {stats.Armor}  ·  RNG {stats.Range}"))),
            tile.Art);
        Assert.Equal(("+1", "Astral Railgunner +1"), (tile.Badges.Upgrade, tile.Name));
    }

    [Fact]
    public void TheRunsJudgementLightsAHeroNotTheCardsRarity()
    {
        Assert.True(Single(_samples.Catalog.DeckCard(1, _samples.Unit) with { IsHero = true }).Look.IsHero);
        Assert.False(Single(_samples.Catalog.DeckCard(5, _samples.HeroicUnit) with { IsHero = false }).Look.IsHero);
    }

    [Fact]
    public void ACardDeployingAUnitTheCatalogLacksStopsTheDeckTab()
    {
        CardDefinition lost = _samples.Unit with { Play = _samples.Unit.Play with { DeployUnitDefId = new UnitDefId("unit_not_in_the_catalog") } };
        RunCardSnapshot card = _samples.Catalog.DeckCard(1, _samples.Unit) with { Definition = lost };

        Assert.Throws<KeyNotFoundException>(() => Single(card));
    }

    [Fact]
    public void AGearModuleTheCatalogLacksStopsTheDeckTab()
    {
        RunCardSnapshot card = Carrying(_samples.Catalog.DeckCard(2, _samples.Banner), new ItemDefId("item_not_in_the_catalog"));

        Assert.Throws<KeyNotFoundException>(() => Single(card));
    }

    [Fact]
    public void AnEnchantedCardNamesItsEnchantmentAsEveryScreenMarksItWithWhatItDoes()
    {
        RunCardSnapshot printed = _samples.Catalog.DeckCard(2, _samples.Banner);

        DeckCardTileModel tile = Single(printed with { Loadout = printed.Loadout with { Enchantment = _samples.Bastion } });

        Assert.Equal(new DeckEnchantmentModel(EnchantmentBadgeText.For(_samples.Bastion.Name), _samples.Bastion.Description), tile.Enchantment);
    }

    [Fact]
    public void AnEnchantmentWithNoDescriptionIsNamedAlone()
    {
        RunCardSnapshot printed = _samples.Catalog.DeckCard(2, _samples.Banner);
        CardEnchantmentDefinition terse = _samples.Bastion with { Description = string.Empty };

        DeckCardTileModel tile = Single(printed with { Loadout = printed.Loadout with { Enchantment = terse } });

        Assert.Null(tile.Enchantment!.Description);
    }

    [Fact]
    public void AnEnchantmentWithNoNameIsNotShown()
    {
        RunCardSnapshot printed = _samples.Catalog.DeckCard(2, _samples.Banner);
        CardEnchantmentDefinition nameless = _samples.Bastion with { Name = string.Empty };

        Assert.Null(Single(printed with { Loadout = printed.Loadout with { Enchantment = nameless } }).Enchantment);
    }

    [Fact]
    public void ACardThatCanCarryGearShowsItsSlotsAndWhatItCarries()
    {
        DeckCardTileModel tile = Single(Carrying(_samples.Catalog.DeckCard(2, _samples.Banner), _samples.Fang.Id));

        CardGearModel gear = Assert.IsType<CardGearModel>(tile.Gear);
        Assert.Equal((2, "GEAR SLOTS  1/2"), (gear.RunCardId.Value, gear.Header));
        Assert.Equal([_samples.Fang.Id], gear.Mounted.Select(module => module.Item));
        Assert.Null(gear.Offer);
    }

    [Fact]
    public void WhileAModuleIsArmedACardWithAFreeSlotIsOfferedIt()
    {
        RunSnapshot run = _samples.Run(Inventory(
            [
                Carrying(_samples.Catalog.DeckCard(1, _samples.Unit), _samples.Fang.Id),
                Carrying(_samples.Catalog.DeckCard(2, _samples.Banner), _samples.Fang.Id, _samples.Injector.Id)
            ],
            [_samples.Injector.Id],
            []));
        DeckViewerState state = Shown(_samples.Source(run));
        state.Selection.Toggle(new StashPick(_samples.Injector.Id, 0));

        IReadOnlyList<DeckCardTileModel> tiles = DeckCardsMapper.Map(state);

        Assert.Equal(_samples.Injector.Id, tiles[0].Gear!.Offer!.Item);
        Assert.Null(tiles[1].Gear!.Offer);
    }

    [Fact]
    public void AllAdmitsEveryCardAndEachOtherFilterOnlyTheCardsOfItsType()
    {
        Assert.All(Enum.GetValues<CardType>(), type => Assert.True(DeckCardsMapper.Admits(DeckFilter.All, type)));
        Assert.Equal(
            [(DeckFilter.Unit, CardType.Unit), (DeckFilter.Banner, CardType.Banner), (DeckFilter.Order, CardType.Order), (DeckFilter.Augment, CardType.Augment)],
            from filter in Enum.GetValues<DeckFilter>()
            where filter != DeckFilter.All
            from type in Enum.GetValues<CardType>()
            where DeckCardsMapper.Admits(filter, type)
            select (filter, type));
    }

    [Fact]
    public void UnknownFilterThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => DeckCardsMapper.Admits((DeckFilter)999, CardType.Unit));

    private DeckCardTileModel Single(RunCardSnapshot card) =>
        Assert.Single(DeckCardsMapper.Map(Shown(_samples.Source(_samples.Run(Inventory([card], [], []))))));

    private string NamesShown(RunSnapshot run, DeckFilter filter)
    {
        DeckViewerState state = Shown(_samples.Source(run));
        state.Select(filter);
        return string.Join(", ", DeckCardsMapper.Map(state).Select(tile => tile.Name));
    }
}
