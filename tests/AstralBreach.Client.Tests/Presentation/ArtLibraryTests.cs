using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class ArtLibraryTests
{
    [Fact]
    public void BakedPortraitsMapPromotionStagesAndCacheStripOnceAcrossTiers()
    {
        var requests = new List<(string Path, int Upscale)>();
        int stripAttachedCount = 0;
        var baked = new BakedUnitArt(
            () => """{"units":[{"unitId":"Forge_Hero"}]}""",
            (path, upscale) =>
            {
                requests.Add((path, upscale));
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
                ("res://Assets/Units/Forge_Hero_standard.png", 1),
                ("res://Assets/Units/Forge_Hero_strip.png", 1),
                ("res://Assets/Units/Forge_Hero_elite.png", 1),
                ("res://Assets/Units/Forge_Hero_champion.png", 1),
            ],
            requests);
        Assert.Equal(3, stripAttachedCount);
    }

    [Fact]
    public void InvalidPromotionStageThrowsArgumentOutOfRangeException()
    {
        var baked = new BakedUnitArt(() => """{"units":[{"unitId":"forge_hero"}]}""", (_, _) => null!);
        var art = new ArtLibrary(baked, _ => null!, (_, _) => { });

        Assert.Throws<ArgumentOutOfRangeException>(() => art.GetUnitPortrait("forge_hero", (PromotionStage)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => art.GetUnitPortrait("unbaked_hero", (PromotionStage)99));
    }

    [Fact]
    public void UnbakedUnitFallsBackToRenderedPortraitAndCachesIt()
    {
        var rendered = new List<string>();
        var baked = new BakedUnitArt(() => """{"units":[{"unitId":"forge_hero"}]}""", (_, _) => null!);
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
        var baked = new BakedUnitArt(() => """{"units":[]}""", (_, _) => null!);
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
}
