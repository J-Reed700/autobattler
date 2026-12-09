using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class UnitDossierMapperTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void AnAllysDossierWearsThePlayersAccent()
    {
        UnitDossierHeaderModel header = Map(DossierUnits.Ally).Header;

        Assert.Equal(AstralPalette.PlayerAccent, header.Accent);
        Assert.Equal(AstralPalette.PlayerAccent.Lerp(AstralPalette.TextSecondary, 0.35f), header.EyebrowInk);
    }

    [Fact]
    public void AnEnemysDossierWearsTheEnemysAccent() => Assert.Equal(AstralPalette.EnemyAccent, Map(DossierUnits.Hostile).Header.Accent);

    [Fact]
    public void TheEyebrowNamesTheUnitsSideTierAndArchetype()
    {
        Assert.Equal("ALLY · T1 · VANGUARD", Map(DossierUnits.Ally).Header.Eyebrow);
        Assert.Equal("HOSTILE · T2 · VANGUARD", Map(DossierUnits.Hostile.AtTier(2)).Header.Eyebrow);
        Assert.Equal("BOSS · T1 · VANGUARD", Map(DossierUnits.Hostile.AsClass(UnitClass.Boss)).Header.Eyebrow);
    }

    [Fact]
    public void TheHeaderNamesTheUnitAndShowsItsPortrait()
    {
        UnitDossierHeaderModel header = Map(DossierUnits.Ally).Header;

        Assert.Equal("Test Unit", header.Name);
        Assert.Equal(new UnitDefId("railgunner"), header.Portrait);
    }

    [Theory]
    [InlineData(1, PromotionStage.Base)]
    [InlineData(2, PromotionStage.Veteran)]
    [InlineData(3, PromotionStage.Apex)]
    [InlineData(4, PromotionStage.PastApex)]
    public void TheHeaderShowsThePortraitForTheUnitsStage(int tier, PromotionStage stage)
    {
        Assert.Equal(stage, Map(DossierUnits.Ally.AtTier(tier)).Header.Stage);
    }

    [Theory]
    [InlineData(1, "★ TIER 1")]
    [InlineData(2, "★★ VETERAN")]
    [InlineData(3, "★★★ APEX")]
    public void TheTierBadgeNamesTheUnitsTierAndOpensAscension(int tier, string text)
    {
        DossierBadgeModel badge = Assert.Single(Map(DossierUnits.Ally.AtTier(tier)).Tags.Leading);

        Assert.Equal(text, badge.Text);
        Assert.Equal("ascension", badge.GlossaryId);
    }

    [Fact]
    public void TheTierBadgeBrightensWithTheTier()
    {
        Assert.Equal(AstralPalette.TextSecondary, Map(DossierUnits.Ally).Tags.Leading[0].Accent);
        Assert.Equal(AstralPalette.ForgeMoltenGold, Map(DossierUnits.Ally.AtTier(2)).Tags.Leading[0].Accent);
        Assert.Equal(AstralPalette.TierApexGold, Map(DossierUnits.Ally.AtTier(3)).Tags.Leading[0].Accent);
    }

    [Fact]
    public void ALegendaryHeroLeadsWithItsHeroTag()
    {
        IReadOnlyList<DossierBadgeModel> leading = Map(DossierUnits.Ally.AsLegendaryHero()).Tags.Leading;

        Assert.Equal(["HERO", "★ TIER 1"], leading.Select(badge => badge.Text));
        Assert.Equal("legendary_hero", leading[0].GlossaryId);
    }

    [Fact]
    public void TheMicroTagNamesTheUnitsClass() => Assert.Equal("CHAMPION", Map(DossierUnits.Ally).Tags.MicroTag);

    [Fact]
    public void TheArchetypeTagOpensItsEntryInThePlayersAccent()
    {
        DossierBadgeModel archetype = Assert.Single(Map(DossierUnits.Hostile.Moving(MovementArchetype.PhaseStalker)).Tags.Trailing);

        Assert.Equal("PHASE STALKER", archetype.Text);
        Assert.Equal("phase_stalker", archetype.GlossaryId);
        Assert.Equal(AstralPalette.PlayerAccent, archetype.Accent);
    }

    [Fact]
    public void AReformingThornedFrozenUnitIsTaggedSoAfterItsArchetype()
    {
        UnitDefinition reforming = DossierDefinitions.Plain with { Reforming = true };

        UnitDossierModel dossier = UnitDossierMapper.Map(DossierUnits.Ally.WithThorns(6).Frozen(), reforming, _catalog, CommanderCosmeticLook.Empty);

        Assert.Equal(["VANGUARD", "REFORMING", "THORNS 6", "FROZEN"], dossier.Tags.Trailing.Select(badge => badge.Text));
        Assert.Equal(["vanguard", "reforming", "thorns", "freeze"], dossier.Tags.Trailing.Select(badge => badge.GlossaryId));
    }

    [Fact]
    public void TheUnitsTraitsAreBadgedInOrder() => Assert.Equal(
        ["trait_flux", "trait_aegis"],
        Map(DossierUnits.Ally.WithTraits(UnitTrait.Flux, UnitTrait.Aegis)).Traits.Select(badge => badge.GlossaryId));

    [Fact]
    public void TheTargetingLineNamesWhomTheUnitAttacks() => Assert.Equal("TARGET: NEAREST", Map(DossierUnits.Ally).Targeting);

    [Fact]
    public void TheHpBarReadsTheUnitsHpOutOfItsMax() => Assert.Equal(
        new VitalBarModel("HP", "12 / 20", 12, 20, AstralPalette.HpGreen),
        Map(DossierUnits.Ally.AtHp(12, 20)).Vitals.Hp);

    [Fact]
    public void ABarsFillStaysInsideItsSpanOfAtLeastOne()
    {
        Assert.Equal(new VitalBarModel("HP", "-3 / 0", 0, 1, AstralPalette.HpGreen), Map(DossierUnits.Ally.AtHp(-3, 0)).Vitals.Hp);
        Assert.Equal(20.0, Map(DossierUnits.Ally.AtHp(25, 20)).Vitals.Hp.Value);
    }

    [Fact]
    public void AnUnshieldedUnitWithoutManaHasOnlyItsHpBar()
    {
        UnitVitalsModel vitals = Map(DossierUnits.Ally).Vitals;

        Assert.Null(vitals.Shield);
        Assert.Null(vitals.Mana);
    }

    [Fact]
    public void AShieldSpansTheLargerOfItselfAndTheHull()
    {
        Assert.Equal(new VitalBarModel("SHD", "30", 30, 30, AstralPalette.ShieldCyan), Map(DossierUnits.Ally.Shielded(30)).Vitals.Shield);
        Assert.Equal(20.0, Map(DossierUnits.Ally.Shielded(8)).Vitals.Shield!.Max);
    }

    [Fact]
    public void TheManaBarReadsTheWholeManaFilled() => Assert.Equal(
        new VitalBarModel("MANA", "37 / 100", 37.9, 100, AstralPalette.ManaBlue),
        Map(DossierUnits.Ally.WithMana(37.9, 100)).Vitals.Mana);

    [Fact]
    public void CommanderCosmeticsShowOnlyOnPlayerCommanderDossier()
    {
        HeroCosmeticDefinition crown = _catalog.GetCosmetic(new CosmeticDefId("cos_crown_scrapyard_halo"));
        var look = new CommanderCosmeticLook(crown, null, null, null, null);

        UnitDossierModel playerCmd = UnitDossierMapper.Map(DossierUnits.Ally.AsClass(UnitClass.Commander), DossierDefinitions.Plain, _catalog, look);
        UnitDossierModel nonCmd = UnitDossierMapper.Map(DossierUnits.Ally, DossierDefinitions.Plain, _catalog, look);

        Assert.Equal(look, playerCmd.Header.Cosmetics);
        Assert.Equal(CommanderCosmeticLook.Empty, nonCmd.Header.Cosmetics);
    }

    /// <summary>The portrait shows how far promoted a featured boss shows; the eyebrow and badge name the tier it fights at.</summary>
    [Theory]
    [InlineData(PromotionStage.Veteran)]
    [InlineData(PromotionStage.Apex)]
    public void AFeaturedBossShowsItsFeaturedPortraitButNamesTheTierItFightsAt(PromotionStage shown)
    {
        UnitSnapshot boss = DossierUnits.Hostile.AsClass(UnitClass.Boss).ShownAt(shown);

        UnitDossierModel dossier = Map(boss);

        Assert.Equal(shown, dossier.Header.Stage);
        Assert.Equal("BOSS · T1 · VANGUARD", dossier.Header.Eyebrow);
        Assert.Equal("★ TIER 1", Assert.Single(dossier.Tags.Leading).Text);
    }

    private UnitDossierModel Map(UnitSnapshot unit) => UnitDossierMapper.Map(unit, DossierDefinitions.Plain, _catalog, CommanderCosmeticLook.Empty);
}
