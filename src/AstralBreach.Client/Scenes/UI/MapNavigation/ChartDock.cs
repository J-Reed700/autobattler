using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The panels docked at the chart's foot: the legend at the left, which filters the chart and holds the sketch pen's
/// controls, and the dossier of the hovered node at the right.
/// </summary>
internal static class ChartDock
{
    /// <summary>
    /// Docks the legend in <paramref name="area"/>'s bottom-left corner, driving <paramref name="sketch"/>'s pen and
    /// telling <paramref name="filter"/> of the node type, and whether modified sectors, it picks.
    /// </summary>
    public static void AttachLegend(ArtLibrary art, Control area, StarChartSketchCanvas sketch, Action<MapNodeType?, bool> filter)
    {
        ArgumentNullException.ThrowIfNull(area);
        ArgumentNullException.ThrowIfNull(sketch);
        ArgumentNullException.ThrowIfNull(filter);
        var legendHost = new MarginContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            GrowHorizontal = Control.GrowDirection.End,
            GrowVertical = Control.GrowDirection.Begin
        };
        legendHost.SetAnchorsPreset(Control.LayoutPreset.BottomLeft);
        legendHost.AddThemeConstantOverride("margin_left", 28);
        legendHost.AddThemeConstantOverride("margin_bottom", 22);

        var legend = new StarChartLegendBar(art);
        legend.FilterChanged += filter;
        legend.SketchModeToggled += sketch.SetSketchMode;
        legend.InkColorSelected += sketch.SetInkColor;
        legend.UndoSketchRequested += sketch.UndoStroke;
        legend.ClearSketchRequested += sketch.ClearStrokes;
        sketch.StrokeCountChanged += legend.UpdateStrokeCount;
        legendHost.AddChild(legend);
        area.AddChild(legendHost);
    }

    /// <summary>Docks the dossier of the hovered or pinned node in <paramref name="area"/>'s bottom-right corner.</summary>
    public static StarChartDossierPanel AttachDossier(ArtLibrary art, Control area, Action awakenActBoss)
    {
        ArgumentNullException.ThrowIfNull(area);
        ArgumentNullException.ThrowIfNull(awakenActBoss);
        var dossierHost = new MarginContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            GrowHorizontal = Control.GrowDirection.Begin,
            GrowVertical = Control.GrowDirection.Begin
        };
        dossierHost.SetAnchorsPreset(Control.LayoutPreset.BottomRight);
        dossierHost.AddThemeConstantOverride("margin_right", 30);
        dossierHost.AddThemeConstantOverride("margin_bottom", 22);
        var dossier = new StarChartDossierPanel(art);
        dossier.AwakenBossRequested += awakenActBoss;
        dossierHost.AddChild(dossier);
        area.AddChild(dossierHost);
        return dossier;
    }
}
