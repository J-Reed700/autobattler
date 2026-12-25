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
    public void UnknownKeysThrowKeyNotFoundException()
    {
        Assert.False(MapEmblemRenderer.IsKnown("map_icon_unknown"));
        Assert.False(CardArtRenderer.IsKnown("card_art_unknown"));
        Assert.True(MapEmblemRenderer.IsKnown("map_icon_elite"));
        Assert.True(CardArtRenderer.IsKnown("card_art_relic_cache"));
        Assert.Throws<KeyNotFoundException>(() => MapEmblemRenderer.Render("map_icon_unknown"));
        Assert.Throws<KeyNotFoundException>(() => CardArtRenderer.Render("card_art_unknown"));
    }

    [Fact]
    public void UnknownEmblemKindThrows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MapEmblemModels.Build((MapEmblemKind)999));
    }

    [Theory]
    [InlineData("map_icon_elite", 64)]
    [InlineData("map_icon_armory", 40)]
    public void EmblemRendersAtScaledCustomSize(string key, int size)
    {
        PixelCanvas emblem = MapEmblemRenderer.Render(key, size);
        Assert.Equal((size, size), (emblem.Width, emblem.Height));
    }
}
