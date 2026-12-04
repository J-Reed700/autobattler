using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Scenes.UI.MapNavigation.ActMapSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class ChartFocusTests
{
    [Fact]
    public void WithNothingHoveredOrFilteredNoMedallionStandsOut()
    {
        var focus = new ChartFocus();

        Assert.Equal(new MedallionFocus(Dimmed: false, Spotlighted: false), focus.For(Id(1), MapNodeType.Elite, SectorModifier.None));
    }

    [Fact]
    public void ATypeFilterSpotlightsItsNodesAndDimsTheRest()
    {
        var focus = new ChartFocus();
        focus.Filter(MapNodeType.Elite, hazard: false);

        Assert.Equal(new MedallionFocus(false, true), focus.For(Id(1), MapNodeType.Elite, SectorModifier.None));
        Assert.Equal(new MedallionFocus(true, false), focus.For(Id(2), MapNodeType.Skirmish, SectorModifier.IonStorm));
    }

    [Fact]
    public void TheHazardFilterSpotlightsModifiedSectors()
    {
        var focus = new ChartFocus();
        focus.Filter(type: null, hazard: true);

        Assert.Equal(new MedallionFocus(false, true), focus.For(Id(2), MapNodeType.Skirmish, SectorModifier.IonStorm));
        Assert.Equal(new MedallionFocus(true, false), focus.For(Id(1), MapNodeType.Elite, SectorModifier.None));
    }

    [Fact]
    public void BothFiltersTogetherSpotlightAnyNodeEitherPicks()
    {
        var focus = new ChartFocus();
        focus.Filter(MapNodeType.Elite, hazard: true);

        Assert.True(focus.For(Id(1), MapNodeType.Elite, SectorModifier.None).Spotlighted);
        Assert.True(focus.For(Id(2), MapNodeType.Skirmish, SectorModifier.IonStorm).Spotlighted);
        Assert.True(focus.For(Id(3), MapNodeType.Skirmish, SectorModifier.None).Dimmed);
    }

    [Fact]
    public void AHoverDimsEveryNodeOffItsPathsWhateverTheFilter()
    {
        var focus = new ChartFocus();
        focus.Filter(MapNodeType.Elite, hazard: false);
        focus.Preview(new HashSet<MapNodeId> { Id(2), Id(4) });

        Assert.Equal(new MedallionFocus(false, false), focus.For(Id(2), MapNodeType.Skirmish, SectorModifier.None));
        Assert.Equal(new MedallionFocus(true, true), focus.For(Id(1), MapNodeType.Elite, SectorModifier.None));
        Assert.Equal(new MedallionFocus(false, true), focus.For(Id(4), MapNodeType.Elite, SectorModifier.None));
    }

    [Fact]
    public void EndingThePreviewReturnsToTheFilter()
    {
        var focus = new ChartFocus();
        focus.Filter(MapNodeType.Elite, hazard: false);
        focus.Preview(new HashSet<MapNodeId> { Id(2) });
        focus.EndPreview();

        Assert.Equal(new MedallionFocus(true, false), focus.For(Id(2), MapNodeType.Skirmish, SectorModifier.None));
    }

    [Fact]
    public void ClearingTheFilterLeavesNoMedallionDimmed()
    {
        var focus = new ChartFocus();
        Assert.False(focus.HasFilter);

        focus.Filter(MapNodeType.Elite, hazard: true);
        Assert.True(focus.HasFilter);

        focus.Filter(type: null, hazard: false);
        Assert.False(focus.HasFilter);
        Assert.Equal(new MedallionFocus(false, false), focus.For(Id(3), MapNodeType.Skirmish, SectorModifier.None));
    }
}
