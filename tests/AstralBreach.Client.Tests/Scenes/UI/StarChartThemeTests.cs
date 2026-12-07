using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.UI;

public sealed class StarChartThemeTests
{
    [Fact]
    public void EveryCampaignActHasEveryReading()
    {
        foreach (int act in Enumerable.Range(RunActs.First, RunActs.Total))
        {
            Assert.NotEmpty(StarChartTheme.GetActTitle(act));
            Assert.NotEmpty(StarChartTheme.GetActSubtitle(act));
            Assert.NotEmpty(StarChartTheme.GetActBackdropKey(act));
            _ = StarChartTheme.GetActAccent(act);
            _ = StarChartTheme.GetFolioPaperLight(act);
            _ = StarChartTheme.GetFolioPaperDark(act);
            _ = StarChartTheme.GetFolioEdgeTint(act);
            _ = StarChartTheme.GetFolioInkColor(act);
            Assert.NotEmpty(StarChartTheme.GetSectorSpan(act, 0).Title);
        }
    }

    [Fact]
    public void TheSectorSpansTileTheActsFloorsAndMarkTheVaultTheForgeAndTheBoss()
    {
        (string, int, int)[] spans = [.. Enumerable.Range(0, StarChartTheme.GetSectorSpanCount(1)).Select(span => StarChartTheme.GetSectorSpan(1, span))];

        Assert.Equal([(0, 2), (3, 5), (6, 6), (7, 9), (10, 10), (11, 11)], spans.Select(span => (span.Item2, span.Item3)));
        Assert.Equal(11, spans[^1].Item3);
    }

    [Fact]
    public void Act4MythicBreachHasThreeGauntletSectorSpans()
    {
        Assert.Equal(3, StarChartTheme.GetSectorSpanCount(RunActs.MythicFinal));
        (string, int, int)[] spans = [.. Enumerable.Range(0, 3).Select(span => StarChartTheme.GetSectorSpan(RunActs.MythicFinal, span))];

        Assert.Equal([(0, 0), (1, 1), (2, 2)], spans.Select(span => (span.Item2, span.Item3)));
    }

    [Fact]
    public void Act5VoidDimensionHasSixSingleFloorSectorSpans()
    {
        Assert.Equal(6, StarChartTheme.GetSectorSpanCount(RunActs.Total));
        (string, int, int)[] spans = [.. Enumerable.Range(0, 6).Select(span => StarChartTheme.GetSectorSpan(RunActs.Total, span))];

        Assert.Equal([(0, 0), (1, 1), (2, 2), (3, 3), (4, 4), (5, 5)], spans.Select(span => (span.Item2, span.Item3)));
        Assert.Equal("THE VOID DIMENSION", StarChartTheme.GetActTitle(RunActs.Total));
        Assert.Equal("bg_act5_void_dimension", StarChartTheme.GetActBackdropKey(RunActs.Total));
    }

    [Theory]
    [InlineData(RunActs.First - 1)]
    [InlineData(RunActs.Total + 1)]
    public void AnActWithNoStarChartThemeIsRefusedByEveryReading(int act)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetActTitle(act));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetActSubtitle(act));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetActBackdropKey(act));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetActAccent(act));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetFolioPaperLight(act));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetFolioPaperDark(act));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetFolioEdgeTint(act));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetFolioInkColor(act));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetSectorSpan(act, 0));
    }

    [Fact]
    public void EveryNodeTypeHasAColorAnIconAndAName()
    {
        foreach (MapNodeType type in Enum.GetValues<MapNodeType>())
        {
            Assert.NotEmpty(StarChartTheme.GetNodeIconKey(type));
            Assert.NotEmpty(StarChartTheme.FormatNodeType(type));
            Assert.True(StarChartTheme.GetNodeDiameter(type) > 0);
            _ = StarChartTheme.GetNodeColor(type);
        }
    }

    [Fact]
    public void ABossIsDrawnWithTheEliteEmblemOnPurpose() =>
        Assert.Equal(StarChartTheme.GetNodeIconKey(MapNodeType.Elite), StarChartTheme.GetNodeIconKey(MapNodeType.Boss));

    [Fact]
    public void ANodeTypeThatIsNoneOfThemIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetNodeIconKey((MapNodeType)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.FormatNodeType((MapNodeType)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetNodeColor((MapNodeType)99));
    }

    [Fact]
    public void TheRadiusIsHalfTheDiameter()
    {
        foreach (MapNodeType type in Enum.GetValues<MapNodeType>())
        {
            Assert.Equal(StarChartTheme.GetNodeDiameter(type) / 2f, StarChartTheme.GetNodeRadius(type));
        }
    }

    [Fact]
    public void ModifierAndSpanAndSketchInkRejectUnsupportedValues()
    {
        foreach (SectorModifier modifier in Enum.GetValues<SectorModifier>())
        {
            if (modifier == SectorModifier.None)
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetModifierColor(modifier));
            }
            else
            {
                _ = StarChartTheme.GetModifierColor(modifier);
            }
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetModifierColor((SectorModifier)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetSectorSpan(1, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetSectorSpan(1, 6));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetSketchInkColor((SketchInk)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => StarChartTheme.GetSketchSwatchColor((SketchInk)99));
    }
}
