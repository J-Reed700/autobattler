using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The act map's frame: the screen filling the window over the act's painted backdrop, and the column that stacks the
/// header bar over the chart.
/// </summary>
internal sealed class ActMapFrame
{
    // The backdrop the map opens on, before it is shown an act.
    private const string OpeningBackdrop = "bg_act_map";

    private readonly SwitchableBackdrop _backdrop;

    /// <summary>Builds the frame into <paramref name="screen"/>, over the opening backdrop, with an empty column.</summary>
    public ActMapFrame(ArtLibrary art, Control screen)
    {
        ArgumentNullException.ThrowIfNull(screen);
        screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        screen.MouseFilter = Control.MouseFilterEnum.Stop;

        _backdrop = new SwitchableBackdrop(art, OpeningBackdrop, scrimAlpha: 0.62f);
        screen.AddChild(_backdrop.Host);
        _backdrop.Show(OpeningBackdrop);

        Column = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        Column.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        Column.AddThemeConstantOverride("separation", 0);
        screen.AddChild(Column);
    }

    /// <summary>The column the header bar and the chart stack in, top to bottom.</summary>
    public VBoxContainer Column { get; }

    /// <summary>Paints the backdrop whose key is <paramref name="backdrop"/>.</summary>
    public void ShowBackdrop(string backdrop) => _backdrop.Show(backdrop);
}
