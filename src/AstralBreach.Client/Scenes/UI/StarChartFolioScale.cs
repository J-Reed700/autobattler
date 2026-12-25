using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Pure geometry and styling for the star-chart folio's engraved floor scale and sector headers, computed directly
/// from the Domain-owned <see cref="ActMapLayoutSnapshot"/> so the folio never re-derives boss or milestone floors.
/// </summary>
internal static class StarChartFolioScale
{
    public static (string Label, float Width, Color Color, bool ShowDiamond) FloorTick(
        ActMapLayoutSnapshot layout,
        int floor,
        int currentFloor,
        IReadOnlySet<int> reachableFloors,
        Color ink)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(reachableFloors);

        bool isCurrent = floor == currentFloor;
        bool isReachable = reachableFloors.Contains(floor);
        bool isBoss = floor == layout.BossFloor;
        bool highlighted = isReachable || isCurrent;

        Color col = highlighted
            ? StarChartPalette.FolioFloorActiveInk
            : isBoss
                ? StarChartPalette.FolioFloorBossInk
                : StarChartTheme.WithAlpha(ink, 0.58f);

        string label = isBoss ? $"{floor + 1:00} BOSS" : $"{floor + 1:00}";
        float width = isBoss ? 64f : 28f;
        return (label, width, col, highlighted);
    }

    public static IReadOnlyList<(string Title, float LeftX, float Width)> SectorHeaders(
        int actNumber,
        ActMapLayoutSnapshot layout,
        Vector2 canvasSize)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ImmutableArray<string> titles = StarChartTheme.GetSectorTitles(actNumber);
        IReadOnlyList<MapSectorSpanSnapshot> spans = layout.SectorSpans;
        if (titles.Length != spans.Count)
        {
            throw new InvalidOperationException($"Act {actNumber} theme defines {titles.Length} sector titles for {spans.Count} layout spans.");
        }

        var headers = new (string Title, float LeftX, float Width)[spans.Count];
        for (int s = 0; s < spans.Count; s++)
        {
            MapSectorSpanSnapshot span = spans[s];
            float x1 = StarChartLayoutSolver.GetFloorX(span.StartFloor, layout.TotalFloors, canvasSize) - 14f;
            float x2 = StarChartLayoutSolver.GetFloorX(span.EndFloor, layout.TotalFloors, canvasSize) + 14f;
            float width = Math.Max(78f, x2 - x1);
            headers[s] = (titles[s], (x1 + x2 - width) * 0.5f, width);
        }

        return headers;
    }
}
