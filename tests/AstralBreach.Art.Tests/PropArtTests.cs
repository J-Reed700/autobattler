using AstralBreach.Art.Props.Banners;
using AstralBreach.Art.Props.Emblems;
using PixelForge.Imaging;

namespace AstralBreach.Art.Tests;

/// <summary>Map emblems and card banners: every key renders at its native size, and keys look different.</summary>
public sealed class PropArtTests
{
    public static TheoryData<string> EmblemKeys() => [.. MapEmblemRenderer.KnownKeys];

    public static TheoryData<string> BannerKeys() => [.. CardArtRenderer.KnownKeys];

    [Theory]
    [MemberData(nameof(EmblemKeys))]
    public void EmblemRendersAtNativeSize(string key)
    {
        PixelCanvas emblem = MapEmblemRenderer.Render(key);
        Assert.Equal((MapEmblemRenderer.NativeSize, MapEmblemRenderer.NativeSize), (emblem.Width, emblem.Height));
    }

    [Theory]
    [MemberData(nameof(BannerKeys))]
    public void BannerRendersAtNativeSize(string key)
    {
        PixelCanvas banner = CardArtRenderer.Render(key);
        Assert.Equal((CardArtFormat.Banner.Width, CardArtFormat.Banner.Height), (banner.Width, banner.Height));
        PixelCanvas strip = CardArtRenderer.Render(key, CardArtFormat.Strip);
        Assert.Equal((CardArtFormat.Strip.Width, CardArtFormat.Strip.Height), (strip.Width, strip.Height));
    }

    [Fact]
    public void EveryEmblemIsDistinct()
    {
        var images = MapEmblemRenderer.KnownKeys.Select(k => Convert.ToBase64String(MapEmblemRenderer.Render(k).ToRgbaBytes())).ToList();
        Assert.Equal(images.Count, images.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void EveryBannerIsDistinct()
    {
        var images = CardArtRenderer.KnownKeys.Select(k => Convert.ToBase64String(CardArtRenderer.Render(k).ToRgbaBytes())).ToList();
        Assert.Equal(images.Count, images.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void UnknownKeysFallBackInsteadOfThrowing()
    {
        Assert.Equal(MapEmblemRenderer.Render("map_icon_elite").ToRgbaBytes(), MapEmblemRenderer.Render("map_icon_unknown").ToRgbaBytes());
        Assert.Equal(CardArtRenderer.Render("card_art_relic_cache").ToRgbaBytes(), CardArtRenderer.Render("card_art_unknown").ToRgbaBytes());
    }
}
