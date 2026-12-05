using System.Text.Json;
using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Reviews;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Tests.Imaging;

/// <summary>A canvas size is checked where it is read, so neither an override's tier nor a review's annotation can hold one that is no canvas.</summary>
public sealed class CanvasSizeTests
{
    /// <summary>The <c>canvasSize</c> values that name no canvas: a zero or negative side, the wrong number of sides, or none.</summary>
    public static TheoryData<string> NoCanvas => ["[0, 256]", "[256, 0]", "[-1, 256]", "[256, -1]", "[256]", "[256, 256, 1]", "null"];

    /// <summary>An override tier and a review annotation both read <c>[width, height]</c> as that canvas.</summary>
    [Fact]
    public void ACanvasSizeIsReadAsWidthThenHeight()
    {
        CanvasSize expected = new(256, 192);

        Assert.Equal(expected, JsonSerializer.Deserialize<PfoTierData>(TierWith("[256, 192]"), StudioJson.CamelCase)!.CanvasSize);
        Assert.Equal(expected, JsonSerializer.Deserialize<ReviewAnnotation>(AnnotationWith("[256, 192]"), StudioJson.CamelCase)!.CanvasSize);
    }

    /// <summary>An override tier whose canvasSize is no canvas is refused as it is read, at its canvasSize.</summary>
    [Theory]
    [MemberData(nameof(NoCanvas))]
    public void AnOverrideTierOnNoCanvasIsRefusedAsItIsRead(string canvasSize)
    {
        JsonException refused = Assert.Throws<JsonException>(
            () => JsonSerializer.Deserialize<PfoTierData>(TierWith(canvasSize), StudioJson.CamelCase));
        Assert.Equal("$.canvasSize", refused.Path);
    }

    /// <summary>A review annotation whose canvasSize is no canvas is refused as it is read, at its canvasSize.</summary>
    [Theory]
    [MemberData(nameof(NoCanvas))]
    public void AReviewAnnotationOnNoCanvasIsRefusedAsItIsRead(string canvasSize)
    {
        JsonException refused = Assert.Throws<JsonException>(
            () => JsonSerializer.Deserialize<ReviewAnnotation>(AnnotationWith(canvasSize), StudioJson.CamelCase));
        Assert.Equal("$.canvasSize", refused.Path);
    }

    /// <summary>A canvas size is written as <c>[width, height]</c>, the shape the web and the saved files use.</summary>
    [Fact]
    public void ACanvasSizeIsWrittenAsWidthThenHeight()
    {
        string json = JsonSerializer.Serialize(new PfoTierData { CanvasSize = new CanvasSize(256, 192) }, StudioJson.CamelCase);

        Assert.Contains("\"canvasSize\":[256,192]", json, StringComparison.Ordinal);
    }

    private static string TierWith(string canvasSize) =>
        $$"""{"canvasSize": {{canvasSize}}, "semanticLayers": [], "rgbaLayers": []}""";

    private static string AnnotationWith(string canvasSize) =>
        $$"""{"id": 1, "tier": "standard", "canvasSize": {{canvasSize}}}""";
}
