using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The act map's nodes: the painted backdrop, the header bar over the star chart, and the toast over the chart's top.
/// It shows what the mapper made of the run, and answers the player through the signals it is given.
/// </summary>
internal sealed class ActMapView
{
    private readonly ActMapFrame _frame;
    private readonly ActMapHud _hud;
    private readonly ChartView _chart;
    private readonly ToastBanner _toast;

    /// <summary>Builds the map into <paramref name="screen"/>, its controls raising <paramref name="signals"/>.</summary>
    public ActMapView(ArtLibrary art, Control screen, ActMapSignals signals)
    {
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(signals);
        _frame = new ActMapFrame(art, screen);
        _hud = new ActMapHud(art, _frame.Column, signals);
        _chart = new ChartView(art, _frame.Column, signals.SelectNode, signals.AwakenActBoss);
        _toast = new ToastBanner(_chart.Area, signals.DismissToast);
    }

    /// <summary>Shows <paramref name="map"/>.</summary>
    public void Show(ActMapModel map)
    {
        ArgumentNullException.ThrowIfNull(map);
        _frame.ShowBackdrop(map.Backdrop);
        _hud.Show(map.Hud);
        _toast.Show(map.Toast);
        if (map.ClearsSketch)
        {
            _chart.ClearSketch();
        }

        _chart.Show(map.Chart);
    }

    /// <summary>Hides the toast.</summary>
    public void HideToast() => _toast.Hide();
}
