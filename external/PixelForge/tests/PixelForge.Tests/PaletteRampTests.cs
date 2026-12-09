using PixelForge.Palette;

namespace PixelForge.Tests;

/// <summary>Ramps must climb in lightness and lean cool in shadow and warm in light, the hue-shifting rule pixel artists use.</summary>
public sealed class PaletteRampTests
{
    [Theory]
    [InlineData("#5f86b0")]
    [InlineData("#8a5a3c")]
    [InlineData("#9cff4a")]
    [InlineData("#3e3048")]
    public void LightnessRisesMonotonically(string hex)
    {
        foreach (RampStyle style in new[] { RampStyle.Material, RampStyle.Metal, RampStyle.Emissive, RampStyle.Backdrop })
        {
            PaletteRamp ramp = PaletteRamp.Create(Rgb.FromHex(hex), style);
            float[] lightness = [.. ramp.Steps.Select(c => Oklch.FromRgb(c).L)];
            Assert.True(lightness.Zip(lightness.Skip(1)).All(p => p.Second > p.First), $"{hex} {style}: {string.Join(", ", lightness)}");
        }
    }

    [Fact]
    public void ShadowsShiftTowardBlueAndHighlightsTowardYellow()
    {
        PaletteRamp ramp = PaletteRamp.Create(Rgb.FromHex("#3f8a86"), RampStyle.Material);
        float baseHue = Oklch.FromRgb(Rgb.FromHex("#3f8a86")).H;
        Assert.True(HueDistance(Oklch.FromRgb(ramp.Darkest).H, 278f) < HueDistance(baseHue, 278f));
        Assert.True(HueDistance(Oklch.FromRgb(ramp.Brightest).H, 82f) < HueDistance(baseHue, 82f));
    }

    private static float HueDistance(float a, float b)
    {
        float d = MathF.Abs(a - b) % 360f;
        return d > 180f ? 360f - d : d;
    }
}
