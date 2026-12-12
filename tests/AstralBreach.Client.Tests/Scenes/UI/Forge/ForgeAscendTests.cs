using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Forge;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Forge;

/// <summary>The forge's ascend tab: what it shows of the open forge camp's tributes, and what its confirm bar asks of the player's picks.</summary>
public sealed class ForgeAscendTests
{
    private static readonly RunCardId FirstUnit = new(7);
    private static readonly RunCardId SecondUnit = new(8);

    private readonly ForgeDecks _decks = new(ShippedContent.Catalog);
    private readonly ForgeSelection _selection = new();

    [Fact]
    public void TheTabNamesTheRealNumberOfTributesTheForgeOffers()
    {
        ForgeAscensionModel ascension = Forge().Ascension;

        Assert.Equal(2, ascension.Offers.Count);
        Assert.Contains("1 of 2", ascension.TabTooltip, StringComparison.Ordinal);
        Assert.Contains("1 OF 2", ascension.TributeStepHeader, StringComparison.Ordinal);
        Assert.Contains("1 of the 2", ascension.ChooseTributePrompt, StringComparison.Ordinal);
    }

    [Fact]
    public void AForgeOfferingOneTributeSaysSo()
    {
        ForgeCampSnapshot oneOffer = new([ForgeDecks.ActiveForge(Deck(), salvage: 80).AscensionOffers[0]]);

        ForgeCampModel forge = ForgeCampMapper.Map(_decks.Commander(62), Inventory(), _decks.Catalog, oneOffer);

        Assert.Contains("1 of 1", forge.Ascension.TabTooltip, StringComparison.Ordinal);
    }

    [Fact]
    public void OnlyATributeThatNeedsNoSacrificeShowsALedger()
    {
        ForgeAscensionModel ascension = Forge().Ascension;
        ForgeAscendOfferModel bullion = Offer(ascension, ForgeAscensionTributeKind.AstralBullion);
        ForgeAscendOfferModel cannibalize = Offer(ascension, ForgeAscensionTributeKind.UnitCannibalize);

        Assert.False(bullion.RequiresSacrificePick);
        Assert.Contains("Current Salvage: 80", bullion.LedgerFor(target: null), StringComparison.Ordinal);
        Assert.Contains(
            $"{80} → {80 - ForgeDecks.BullionSalvage}",
            bullion.LedgerFor(bullion.Choices.Targets[0]),
            StringComparison.Ordinal);
        Assert.True(cannibalize.RequiresSacrificePick);
        Assert.Throws<InvalidOperationException>(() => cannibalize.LedgerFor(target: null));
        Assert.Throws<InvalidOperationException>(() => bullion.SacrificesFor(target: null));
    }

    [Fact]
    public void ACardTributeListsTheOtherUnitsOfTheDeckForThePickedTarget()
    {
        ForgeAscendOfferModel cannibalize = Offer(Forge().Ascension, ForgeAscensionTributeKind.UnitCannibalize);
        ForgeAscendTargetModel target = cannibalize.Choices.Targets.Single(shown => shown.Card.RunCardId == FirstUnit);

        Assert.Empty(cannibalize.SacrificesFor(target: null));
        Assert.Equal(ForgeSacrifice.OfCard(SecondUnit), Assert.Single(cannibalize.SacrificesFor(target)).Key);
    }

    [Fact]
    public void ASacrificeIsRequiredOnlyWhenTheTributeAsksForOne()
    {
        ForgeAscensionModel ascension = Forge().Ascension;
        ForgeAscendOfferModel bullion = Offer(ascension, ForgeAscensionTributeKind.AstralBullion);
        ForgeAscendOfferModel cannibalize = Offer(ascension, ForgeAscensionTributeKind.UnitCannibalize);

        Assert.Equal(ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.AstralBullion), bullion.PaymentWith(picked: null));
        Assert.Equal(
            ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.UnitCannibalize, SecondUnit),
            cannibalize.PaymentWith(ForgeSacrifice.OfCard(SecondUnit)));
        Assert.Throws<InvalidOperationException>(() => cannibalize.PaymentWith(picked: null));
    }

    [Fact]
    public void TheBarAsksForATributeBeforeAnythingElse()
    {
        ForgeCampModel forge = Forge();

        Assert.Equal(new ForgeConfirmModel(false, forge.Ascension.ChooseTributePrompt), ForgeConfirmMapper.Ascend(forge, _selection));
    }

    [Fact]
    public void TheBarAsksForAUnitOnceATributeIsPicked()
    {
        _selection.PickAscendTribute(ForgeAscensionTributeKind.AstralBullion);

        ForgeConfirmModel bar = ForgeConfirmMapper.Ascend(Forge(), _selection);

        Assert.False(bar.Ready);
        Assert.Equal(ForgeAscensionText.PickUnitToAscend, bar.Summary);
    }

    [Fact]
    public void ATributeNeedingNoSacrificeIsReadyOnceAUnitIsPicked()
    {
        _selection.PickAscendTribute(ForgeAscensionTributeKind.AstralBullion);
        _selection.PickAscendTarget(FirstUnit);

        ForgeConfirmModel bar = ForgeConfirmMapper.Ascend(Forge(), _selection);

        Assert.True(bar.Ready);
        Assert.StartsWith("Ready: Ascend [", bar.Summary, StringComparison.Ordinal);
    }

    [Fact]
    public void ATributeAUnitCannotPayRightNowIsNotReady()
    {
        List<RunCardSnapshot> loneUnit = [Deck()[0], Deck()[1]];
        ForgeCampModel forge = _decks.Forge(hull: 62, salvage: 80, loneUnit);
        _selection.PickAscendTribute(ForgeAscensionTributeKind.UnitCannibalize);
        _selection.PickAscendTarget(FirstUnit);

        ForgeConfirmModel bar = ForgeConfirmMapper.Ascend(forge, _selection);

        Assert.False(bar.Ready);
        Assert.Equal(ForgeAscensionText.CannotAfford(ForgeAscensionTributeKind.UnitCannibalize), bar.Summary);
    }

    [Fact]
    public void ACardTributeWaitsForItsSacrificeThenIsReady()
    {
        _selection.PickAscendTribute(ForgeAscensionTributeKind.UnitCannibalize);
        _selection.PickAscendTarget(FirstUnit);

        ForgeConfirmModel waiting = ForgeConfirmMapper.Ascend(Forge(), _selection);
        _selection.PickAscendSacrifice(ForgeSacrifice.OfCard(SecondUnit));
        ForgeConfirmModel ready = ForgeConfirmMapper.Ascend(Forge(), _selection);

        Assert.Equal(new ForgeConfirmModel(false, ForgeAscensionText.WaitingForSacrifice(ForgeAscensionTributeKind.UnitCannibalize)), waiting);
        Assert.True(ready.Ready);
    }

    [Fact]
    public void GearOnAnAscendedUnitNamesItsHolderWithItsStarsAndGearOnABaseCopyWithout()
    {
        var fang = new ItemDefId("item_vampiric_fang");
        List<RunCardSnapshot> deck =
        [
            _decks.Catalog.DeckCard(FirstUnit.Value, _decks.Unit).Ascended(PromotionTiers.Veteran),
            _decks.Catalog.DeckCard(SecondUnit.Value, _decks.Unit)
        ];
        ForgeAscensionOfferSnapshot bullion = ForgeDecks.ActiveForge(deck, salvage: 80).AscensionOffers[0];
        ForgeAscensionOfferSnapshot smelt = bullion with
        {
            Tribute = ForgeAscensionTributeKind.GearSmelt,
            Sacrifices = new ForgeAscensionSacrificesSnapshot(
                ForgeSacrificeKind.Gear,
                DestroysNothing: false,
                [GearSacrificeTarget.FromCard(FirstUnit, fang), GearSacrificeTarget.FromCard(SecondUnit, fang)],
                [])
        };

        ForgeCampModel forge = ForgeCampMapper.Map(
            _decks.Commander(62), RunSnapshots.Inventory(80, deck, relics: [], stash: [], minimumDeckSize: 10), _decks.Catalog, new([smelt]));

        string name = _decks.Unit.Name;
        Assert.Equal(
            [
                ForgeAscensionText.GearLocation(GearSacrificeSource.DeckCard, CardStartingTierText.WithBadge(name, PromotionTiers.Veteran)),
                ForgeAscensionText.GearLocation(GearSacrificeSource.DeckCard, name)
            ],
            Offer(forge.Ascension, ForgeAscensionTributeKind.GearSmelt).Choices.SharedSacrifices.Items.Select(static row => row.Badge));
    }

    [Fact]
    public void APickTheTabDoesNotShowIsACallerBug()
    {
        _selection.PickAscendTribute(ForgeAscensionTributeKind.GearSmelt);
        Assert.Throws<InvalidOperationException>(() => ForgeConfirmMapper.Ascend(Forge(), _selection));

        var unitNotShown = new ForgeSelection();
        unitNotShown.PickAscendTribute(ForgeAscensionTributeKind.AstralBullion);
        unitNotShown.PickAscendTarget(new RunCardId(99));
        Assert.Throws<InvalidOperationException>(() => ForgeConfirmMapper.Ascend(Forge(), unitNotShown));

        var sacrificeNotShown = new ForgeSelection();
        sacrificeNotShown.PickAscendTribute(ForgeAscensionTributeKind.UnitCannibalize);
        sacrificeNotShown.PickAscendTarget(FirstUnit);
        sacrificeNotShown.PickAscendSacrifice(ForgeSacrifice.OfCard(new RunCardId(99)));
        Assert.Throws<InvalidOperationException>(() => ForgeConfirmMapper.Ascend(Forge(), sacrificeNotShown));
    }

    [Fact]
    public void ThePickedSacrificeDropsWhenAnotherUnitIsPickedOnlyIfItWasACard()
    {
        _selection.PickAscendTribute(ForgeAscensionTributeKind.GearSmelt);
        _selection.PickAscendSacrifice(ForgeSacrifice.OfRelic(new RelicDefId("relic_found")));
        _selection.PickAscendTarget(FirstUnit);
        Assert.NotNull(_selection.AscendSacrifice);

        _selection.PickAscendSacrifice(ForgeSacrifice.OfCard(SecondUnit));
        _selection.PickAscendTarget(SecondUnit);
        Assert.Null(_selection.AscendSacrifice);
    }

    private ForgeCampModel Forge() => _decks.Forge(hull: 62, salvage: 80, Deck());

    private List<RunCardSnapshot> Deck() =>
    [
        _decks.Catalog.Upgradable(5, _decks.Banner),
        _decks.Catalog.DeckCard(FirstUnit.Value, _decks.Unit),
        _decks.Catalog.DeckCard(SecondUnit.Value, _decks.Unit)
    ];

    private RunInventorySnapshot Inventory() => RunSnapshots.Inventory(80, Deck(), relics: [], stash: [], minimumDeckSize: 10);

    private static ForgeAscendOfferModel Offer(ForgeAscensionModel ascension, ForgeAscensionTributeKind tribute) =>
        ascension.Offers.Single(offer => offer.Tribute == tribute);
}
