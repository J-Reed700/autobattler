using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Tests.Scenes.UI;
using AstralBreach.Client.Tests.Scenes.UI.Deck;
using AstralBreach.Client.Tests.Scenes.UI.Forge;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class ForgeAscensionTextTests
{
    [Theory]
    [InlineData(ForgeAscensionTributeKind.UnitCannibalize, "CHASSIS CANNIBALIZATION")]
    [InlineData(ForgeAscensionTributeKind.BloodTithe, "BLOOD REACTOR TITHE")]
    [InlineData(ForgeAscensionTributeKind.AstralBullion, "ASTRAL BULLION VAULT")]
    [InlineData(ForgeAscensionTributeKind.GearSmelt, "CYBERNETIC SMELTING")]
    [InlineData(ForgeAscensionTributeKind.RelicOffering, "RELIC DISASSEMBLY")]
    [InlineData(ForgeAscensionTributeKind.OverclockedPurge, "OVERCLOCKED PURGE")]
    [InlineData(ForgeAscensionTributeKind.TacticalLiquidation, "TACTICAL LIQUIDATION")]
    public void EveryTributeHasATitleAndSacrificeHeader(ForgeAscensionTributeKind kind, string expectedTitle)
    {
        Assert.Equal(expectedTitle, ForgeAscensionText.TributeTitle(kind));
        Assert.False(string.IsNullOrWhiteSpace(ForgeAscensionText.SacrificeStepHeader(kind)));
        Assert.False(string.IsNullOrWhiteSpace(ForgeAscensionText.CannotAfford(kind)));
    }

    [Fact]
    public void TierCostReadsItsFiguresDirectlyFromTheSnapshot()
    {
        var price = new ForgeAscensionTierPriceSnapshot(PromotionTiers.Apex, SalvageCost: 560, HullHpCost: 0, MaxHpCost: 0, CanAffordResources: true, After(0, 0, 0));
        Assert.Equal("560 Salvage", ForgeAscensionText.TierCost(ForgeAscensionTributeKind.AstralBullion, price));

        var blood = new ForgeAscensionTierPriceSnapshot(PromotionTiers.Veteran, SalvageCost: 80, HullHpCost: 20, MaxHpCost: 7, CanAffordResources: true, After(0, 0, 0));
        Assert.Equal("Lose 20 Hull HP & -7 Max HP + 80 Salvage", ForgeAscensionText.TierCost(ForgeAscensionTributeKind.BloodTithe, blood));
    }

    [Fact]
    public void StartingTierBadgesShowStarsOnlyWhenPromoted()
    {
        Assert.Equal("UNIT", CardStartingTierText.WithBadge("UNIT", PromotionTiers.Base));
        Assert.Equal("UNIT · ★★", CardStartingTierText.WithBadge("UNIT", PromotionTiers.Veteran));
        Assert.Equal("UNIT · ★★★", CardStartingTierText.WithBadge("UNIT", PromotionTiers.Apex));
        Assert.Equal("★ → ★★", CardStartingTierText.Jump(PromotionTiers.Base, PromotionTiers.Veteran));
        Assert.Equal("★★ → ★★★", CardStartingTierText.Jump(PromotionTiers.Veteran, PromotionTiers.Apex));
    }

    [Theory]
    [InlineData(ForgeAscensionTributeKind.UnitCannibalize)]
    [InlineData(ForgeAscensionTributeKind.GearSmelt)]
    [InlineData(ForgeAscensionTributeKind.RelicOffering)]
    [InlineData(ForgeAscensionTributeKind.OverclockedPurge)]
    [InlineData(ForgeAscensionTributeKind.TacticalLiquidation)]
    public void ATributeThatDestroysAnAssetWaitsForItsPickAndShowsNoLedger(ForgeAscensionTributeKind kind)
    {
        Assert.False(string.IsNullOrWhiteSpace(ForgeAscensionText.WaitingForSacrifice(kind)));
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionText.LedgerBeforePick(kind, Commander, salvage: 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionText.LedgerNote(kind, Price(PromotionTiers.Veteran), Commander, salvage: 100));
    }

    [Theory]
    [InlineData(ForgeAscensionTributeKind.AstralBullion)]
    [InlineData(ForgeAscensionTributeKind.BloodTithe)]
    public void AResourceOnlyTributeNeverWaitsForAPick(ForgeAscensionTributeKind kind)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionText.WaitingForSacrifice(kind));
    }

    [Fact]
    public void AResourceTributeShowsItsCurrentFiguresBeforeAUnitIsPicked()
    {
        Assert.Contains("Current Salvage: 500", ForgeAscensionText.LedgerBeforePick(ForgeAscensionTributeKind.AstralBullion, Commander, 500), StringComparison.Ordinal);
        string tithe = ForgeAscensionText.LedgerBeforePick(ForgeAscensionTributeKind.BloodTithe, Commander, 500);
        Assert.Contains("Current Hull: 62/88", tithe, StringComparison.Ordinal);
        Assert.Contains("Salvage: 500", tithe, StringComparison.Ordinal);
    }

    [Fact]
    public void TheOfferLinesNameTheTierJumpTheStarsShow()
    {
        var offer = new ForgeAscensionOfferSnapshot(
            ForgeAscensionTributeKind.AstralBullion,
            Price(PromotionTiers.Veteran),
            Price(PromotionTiers.Apex),
            [],
            new ForgeAscensionSacrificesSnapshot(ForgeSacrificeKind.None, DestroysNothing: true, [], []));

        Assert.StartsWith($"{CardStartingTierText.Jump(PromotionTiers.Base, PromotionTiers.Veteran)}: ", ForgeAscensionText.VeteranOfferLine(offer), StringComparison.Ordinal);
        Assert.StartsWith($"{CardStartingTierText.Jump(PromotionTiers.Veteran, PromotionTiers.Apex)}: ", ForgeAscensionText.ApexOfferLine(offer), StringComparison.Ordinal);
    }

    [Fact]
    public void TheNoUnitNoteNamesTheTopStartingTierAsTheStarsShowIt() =>
        Assert.Contains(PromotionStageText.Named(PromotionTiers.Apex), ForgeAscensionText.NoUnitToAscend, StringComparison.Ordinal);

    [Fact]
    public void ATierNoCardStartsAtHasNoName() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PromotionStageText.Named(PromotionTiers.PastApex));

    [Fact]
    public void TheReadySummariesNameTheSacrificeOnlyWhenOneIsPaid()
    {
        string plain = ForgeAscensionText.ReadySummary("Ally", PromotionTiers.Veteran, "80 Salvage");
        string sacrificing = ForgeAscensionText.ReadySummaryWithSacrifice("Ally", PromotionTiers.Veteran, "80 Salvage", "Other");

        Assert.DoesNotContain("Sacrifice", plain, StringComparison.Ordinal);
        Assert.Contains("Sacrifice [Other]", sacrificing, StringComparison.Ordinal);
    }

    [Fact]
    public void ThePageNamesHowManyTributesTheForgeOffers()
    {
        Assert.Equal("Permanently promote a Unit card's deployment tier by picking 1 of 2 Forge tributes", ForgeAscensionText.AscendTabTooltip(2));
        Assert.Equal("STEP 1: PICK 1 OF 2 FORGE TRIBUTE OPTIONS", ForgeAscensionText.TributeStepHeader(2));
        Assert.Equal("Choose 1 of the 2 Forge tribute options above.", ForgeAscensionText.ChooseTribute(2));
        Assert.Equal("OPTION 2", ForgeAscensionText.OptionEyebrow(2));
    }

    [Fact]
    public void GearIsLocatedWhereTheRunHoldsIt()
    {
        Assert.Equal("STASH", ForgeAscensionText.GearLocation(GearSacrificeSource.Stash, holderName: null));
        Assert.Equal("COMMANDER", ForgeAscensionText.GearLocation(GearSacrificeSource.Commander, holderName: null));
        Assert.Equal("ON: ASTRAL RAILGUNNER", ForgeAscensionText.GearLocation(GearSacrificeSource.DeckCard, "Astral Railgunner"));
        Assert.Throws<ArgumentException>(() => ForgeAscensionText.GearLocation(GearSacrificeSource.DeckCard, holderName: null));
    }

    [Fact]
    public void TheLedgersShowTheResourcesTheSnapshotSaysThePaymentLeaves()
    {
        var bullion = new ForgeAscensionTierPriceSnapshot(PromotionTiers.Veteran, 280, 0, 0, true, After(salvage: 9001, hullHp: 0, maxHp: 0));
        var blood = new ForgeAscensionTierPriceSnapshot(PromotionTiers.Veteran, 80, 20, 7, true, After(salvage: 1234, hullHp: 41, maxHp: 81));

        Assert.Contains("Projected Salvage: 500 → 9001", ForgeAscensionText.LedgerNote(ForgeAscensionTributeKind.AstralBullion, bullion, Commander, 500), StringComparison.Ordinal);
        string tithe = ForgeAscensionText.LedgerNote(ForgeAscensionTributeKind.BloodTithe, blood, Commander, 500);
        Assert.Contains("Projected Hull: 62/88 → 41/81", tithe, StringComparison.Ordinal);
        Assert.Contains("Salvage: 500 → 1234", tithe, StringComparison.Ordinal);
    }

    [Fact]
    public void ACardSacrificeNoteSaysItsGearReturnsToTheStashOnlyWhileItHoldsGear()
    {
        var decks = new ForgeDecks(ShippedContent.Catalog);
        RunCardSnapshot bare = decks.Catalog.DeckCard(7, decks.Unit);
        RunCardSnapshot geared = DeckSamples.Carrying(bare, new ItemDefId("item_vampiric_fang"));

        Assert.Equal(decks.Unit.Description, ForgeAscensionText.CardSacrificeNote(bare));
        Assert.Equal($"{decks.Unit.Description}\n(Equipped gear returns to your Armory Stash.)", ForgeAscensionText.CardSacrificeNote(geared));
    }

    private static ForgeAscensionTierPriceSnapshot Price(int targetTier) =>
        new(targetTier, SalvageCost: 80, HullHpCost: 0, MaxHpCost: 0, CanAffordResources: true, After(0, 0, 0));

    private static RunCommanderSnapshot Commander => RunSnapshots.Commander(ShippedContent.Catalog.GetCommander(new CommanderDefId("vaelis")), currentHp: 62, maxHp: 88);

    private static ForgeAscensionResourcesSnapshot After(int salvage, int hullHp, int maxHp) => new(salvage, hullHp, maxHp);
}
