using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Run;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI;

public sealed class StarChartFolioScaleTests
{
    private static readonly Color Ink = StarChartTheme.GetFolioInkColor(1);

    [Theory]
    [InlineData(1, 11, "12 BOSS", 0, "01")]
    [InlineData(4, 2, "03 BOSS", 1, "02")]
    public void FloorTickLabelsAndStylesOnlyTheLayoutBossFloorAsBoss(
        int actNumber,
        int bossFloor,
        string expectedBossLabel,
        int regularFloor,
        string expectedRegularLabel)
    {
        ActMapLayoutSnapshot layout = LayoutFor(actNumber);

        (string bossLabel, float bossWidth, Color bossColor, bool bossDiamond) =
            StarChartFolioScale.FloorTick(layout, bossFloor, currentFloor: -1, new HashSet<int>(), Ink);
        Assert.Equal(expectedBossLabel, bossLabel);
        Assert.Equal(64f, bossWidth);
        Assert.Equal(StarChartPalette.FolioFloorBossInk, bossColor);
        Assert.False(bossDiamond);

        (string regularLabel, float regularWidth, Color regularColor, bool regularDiamond) =
            StarChartFolioScale.FloorTick(layout, regularFloor, currentFloor: -1, new HashSet<int>(), Ink);
        Assert.Equal(expectedRegularLabel, regularLabel);
        Assert.Equal(28f, regularWidth);
        Assert.Equal(StarChartTheme.WithAlpha(Ink, 0.58f), regularColor);
        Assert.False(regularDiamond);

        // When the boss floor is reachable, it keeps the BOSS label while taking active ink and a diamond marker.
        (string activeBossLabel, _, Color activeBossColor, bool activeBossDiamond) =
            StarChartFolioScale.FloorTick(layout, bossFloor, currentFloor: -1, new HashSet<int> { bossFloor }, Ink);
        Assert.Equal(expectedBossLabel, activeBossLabel);
        Assert.Equal(StarChartPalette.FolioFloorActiveInk, activeBossColor);
        Assert.True(activeBossDiamond);
    }

    [Fact]
    public void SectorHeadersPairEveryActThemeWithItsDomainLayoutSpans()
    {
        var size = new Vector2(1280f, 720f);
        for (int act = RunActs.First; act <= RunActs.Total; act++)
        {
            ActMapLayoutSnapshot layout = LayoutFor(act);
            IReadOnlyList<(string Title, float LeftX, float Width)> headers =
                StarChartFolioScale.SectorHeaders(act, layout, size);

            Assert.Equal(layout.SectorSpans.Count, headers.Count);
            Assert.All(headers, header =>
            {
                Assert.NotEmpty(header.Title);
                Assert.True(header.Width >= 78f);
            });
        }
    }

    [Fact]
    public void SectorHeadersThrowWhenThemeTitleCountDisagreesWithLayoutSpans()
    {
        ActMapLayoutSnapshot mismatched = LayoutFor(1) with { SectorSpans = [new(0, 11)] };

        Assert.Throws<InvalidOperationException>(() =>
            StarChartFolioScale.SectorHeaders(1, mismatched, new Vector2(1280f, 720f)));
    }

    private static ActMapLayoutSnapshot LayoutFor(int actNumber)
    {
        ActMapSpec spec = ActMapLayout.ForAct(actNumber);
        return new ActMapLayoutSnapshot(
            spec.TotalFloors,
            spec.LanesPerFloor,
            spec.BossFloor,
            spec.Milestones.MidActVaultFloor,
            spec.Milestones.PreBossForgeFloor,
            [.. spec.SectorSpans.Select(static s => new MapSectorSpanSnapshot(s.StartFloor, s.EndFloor))]);
    }
}
