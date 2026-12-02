using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The title's page: a full-screen scroll holding the margined, centered column its sections stack in.</summary>
internal sealed class TitlePage
{
    /// <summary>Builds the page, empty, over <paramref name="title"/>'s backdrop.</summary>
    public TitlePage(Control title)
    {
        ArgumentNullException.ThrowIfNull(title);
        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        scroll.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        title.AddChild(scroll);

        var outerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        outerMargin.AddThemeConstantOverride("margin_left", 28);
        outerMargin.AddThemeConstantOverride("margin_right", 28);
        outerMargin.AddThemeConstantOverride("margin_top", 16);
        outerMargin.AddThemeConstantOverride("margin_bottom", 16);
        scroll.AddChild(outerMargin);

        Column = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.Center
        };
        Column.AddThemeConstantOverride("separation", 12);
        outerMargin.AddChild(Column);
    }

    /// <summary>The column the title's sections stack in, top to bottom.</summary>
    public VBoxContainer Column { get; }
}
