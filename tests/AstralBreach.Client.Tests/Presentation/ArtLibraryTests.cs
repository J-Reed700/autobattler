using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class ArtLibraryTests
{
    [Fact]
    public void BakedPortraitsMapPromotionStagesAndCacheStripOnceAcrossTiers()
    {
        var requests = new List<string>();
        int stripAttachedCount = 0;
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"Forge_Hero"}]}""",
            path =>
            {
                requests.Add(path);
                return null!;
            });
        var art = new ArtLibrary(
            baked,
            renderUnitPortrait: id => throw new InvalidOperationException($"Unexpected fallback render for {id}"),
            attachStrip: (_, _) => stripAttachedCount++);

        art.GetUnitPortrait("forge_hero", PromotionStage.Base);
        art.GetUnitPortrait("FORGE_HERO", PromotionStage.Base);
        art.GetUnitPortrait("forge_hero", PromotionStage.Veteran);
        art.GetUnitPortrait("forge_hero", PromotionStage.Apex);
        art.GetUnitPortrait("forge_hero", PromotionStage.PastApex);

        Assert.Equal(
            [
                "res://Assets/Units/Forge_Hero_standard.png",
                "res://Assets/Units/Forge_Hero_strip.png",
                "res://Assets/Units/Forge_Hero_elite.png",
                "res://Assets/Units/Forge_Hero_champion.png",
            ],
            requests);
        Assert.Equal(3, stripAttachedCount);
    }

    [Fact]
    public void InvalidPromotionStageThrowsArgumentOutOfRangeException()
    {
        var baked = new BakedUnitArt(() => """{"units":[{"unitId":"forge_hero"}]}""", _ => null!);
        var art = new ArtLibrary(baked, _ => null!, (_, _) => { });

        Assert.Throws<ArgumentOutOfRangeException>(() => art.GetUnitPortrait("forge_hero", (PromotionStage)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => art.GetUnitPortrait("unbaked_hero", (PromotionStage)99));
    }

    [Fact]
    public void UnbakedUnitFallsBackToRenderedPortraitAndCachesIt()
    {
        var rendered = new List<string>();
        var baked = new BakedUnitArt(() => """{"units":[{"unitId":"forge_hero"}]}""", _ => null!);
        var art = new ArtLibrary(
            baked,
            renderUnitPortrait: id =>
            {
                rendered.Add(id);
                return null!;
            },
            attachStrip: (_, _) => { });

        art.GetUnitPortrait("  custom_unit  ", PromotionStage.Base);
        art.GetUnitPortrait("custom_unit", PromotionStage.Apex);

        Assert.Equal(["custom_unit"], rendered);
    }

    [Fact]
    public async Task GetBackdropReturnsSingleInstanceAcrossConcurrentCallers()
    {
        const int callers = 4;
        var barrier = new Barrier(callers);
        int factoryCalls = 0;
        var baked = new BakedUnitArt(() => """{"units":[]}""", _ => null!);
        var art = new ArtLibrary(
            baked,
            renderBackdrop: _ =>
            {
                barrier.SignalAndWait();
                Interlocked.Increment(ref factoryCalls);
                return new BackdropTextures(null!, null!, null!);
            });

        Task<BackdropTextures>[] tasks = [.. Enumerable.Range(0, callers).Select(_ => Task.Run(() => art.GetBackdrop("bg_act_map")))];
        BackdropTextures[] results = await Task.WhenAll(tasks);

        Assert.True(factoryCalls >= 1);
        for (int i = 1; i < results.Length; i++)
        {
            Assert.Same(results[0], results[i]);
        }
    }

    [Fact]
    public void BakedCutoutsMapPromotionStagesAndCacheOncePerTier()
    {
        var requests = new List<string>();
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"Forge_Hero"}]}""",
            path =>
            {
                requests.Add(path);
                return null!;
            });
        var art = new ArtLibrary(
            baked,
            renderUnitCutout: id => throw new InvalidOperationException($"Unexpected fallback render for {id}"));

        art.GetUnitCutout("forge_hero", PromotionStage.Base);
        art.GetUnitCutout("FORGE_HERO", PromotionStage.Base);
        art.GetUnitCutout("forge_hero", PromotionStage.Veteran);
        art.GetUnitCutout("forge_hero", PromotionStage.Apex);
        art.GetUnitCutout("forge_hero", PromotionStage.PastApex);

        Assert.Equal(
            [
                "res://Assets/Units/Forge_Hero_cutout_standard.png",
                "res://Assets/Units/Forge_Hero_cutout_elite.png",
                "res://Assets/Units/Forge_Hero_cutout_champion.png",
            ],
            requests);
        Assert.Throws<ArgumentOutOfRangeException>(() => art.GetUnitCutout("forge_hero", (PromotionStage)99));
    }

    [Fact]
    public void UnbakedUnitCutoutFallsBackToRenderedSpriteAndCachesIt()
    {
        var rendered = new List<string>();
        var baked = new BakedUnitArt(() => """{"units":[{"unitId":"forge_hero"}]}""", _ => null!);
        var art = new ArtLibrary(
            baked,
            renderUnitCutout: id =>
            {
                rendered.Add(id);
                return null!;
            });

        art.GetUnitCutout("  custom_unit  ", PromotionStage.Base);
        art.GetUnitCutout("custom_unit", PromotionStage.Apex);

        Assert.Equal(["custom_unit"], rendered);
    }

    [Fact]
    public void EveryDomainCardArtKindMapsToAKnownRendererKeyAndUndefinedThrows()
    {
        foreach (CardArtKind kind in Enum.GetValues<CardArtKind>())
        {
            Assert.True(
                AstralBreach.Art.Props.Banners.CardArtRenderer.IsKnown(ArtLibrary.KeyOf(kind)),
                $"{kind} maps to an unknown CardArtRenderer key.");
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => ArtLibrary.KeyOf((CardArtKind)999));
    }

    [Theory]
    [InlineData(CardType.Unit)]
    [InlineData(CardType.Banner)]
    public void UnitAndBannerCardsWithoutDeployUnitThrowOnArtworkResolution(CardType cardType)
    {
        var art = new ArtLibrary(new BakedUnitArt(() => """{"units":[]}""", _ => null!));

        Assert.Throws<InvalidOperationException>(() =>
            art.ResolveCardArtwork(new CardArtSubject(cardType, DeployUnit: null, ArtKind: null, PromotionStage.Base)));
    }

    [Theory]
    [InlineData(CardType.Order)]
    [InlineData(CardType.Augment)]
    public void OrderAndAugmentCardsWithoutArtKindThrowOnArtworkResolution(CardType cardType)
    {
        var art = new ArtLibrary(new BakedUnitArt(() => """{"units":[]}""", _ => null!));

        Assert.Throws<InvalidOperationException>(() =>
            art.ResolveCardArtwork(new CardArtSubject(cardType, DeployUnit: null, ArtKind: null, PromotionStage.Base)));
    }
}
