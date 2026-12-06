using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Shared layout chrome and visual micro-components for the Breach Leaderboard.</summary>
internal static class LeaderboardChrome
{
    public static VBoxContainer AddTray(
        Control parent,
        Color? border = null,
        int padX = 12,
        int padY = 8,
        int separation = 6)
    {
        ArgumentNullException.ThrowIfNull(parent);
        var panel = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(border ?? AstralPalette.Hairline, 2));
        parent.AddChild(panel);

        MarginContainer margin = AddMargins(panel, padX, padY);
        var col = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        col.AddThemeConstantOverride("separation", separation);
        margin.AddChild(col);
        return col;
    }

    public static HBoxContainer AddHorizontalTray(
        Control parent,
        Color? border = null,
        int padX = 12,
        int padY = 8,
        int separation = 10)
    {
        ArgumentNullException.ThrowIfNull(parent);
        var panel = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(border ?? AstralPalette.Hairline, 2));
        parent.AddChild(panel);

        MarginContainer margin = AddMargins(panel, padX, padY);
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", separation);
        margin.AddChild(row);
        return row;
    }

    public static PanelContainer AddPortrait(ArtLibrary art, Control parent, UnitDefId unitId, float size)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(parent);
        var frame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(size, size),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        frame.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, 2));

        var rect = new TextureRect
        {
            Texture = art.GetUnitPortrait(unitId),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        frame.AddChild(rect);
        parent.AddChild(frame);
        return frame;
    }

    public static void AddFillBar(Control parent, Color fillColor, float ratio, float width, float height = 7.0f)
    {
        ArgumentNullException.ThrowIfNull(parent);
        var track = new Control
        {
            CustomMinimumSize = new Vector2(width, height),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };

        var bg = new ColorRect { Color = AstralPalette.Hairline, MouseFilter = Control.MouseFilterEnum.Ignore };
        bg.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        track.AddChild(bg);

        if (float.IsNaN(ratio) || ratio is < 0.0f or > 1.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(ratio), ratio, "Fill bar ratio must be within [0, 1].");
        }

        var fill = new ColorRect
        {
            Color = fillColor,
            AnchorLeft = 0.0f,
            AnchorTop = 0.0f,
            AnchorRight = ratio,
            AnchorBottom = 1.0f,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        track.AddChild(fill);
        parent.AddChild(track);
    }

    public static Button CreatePillButton(string text, bool active, Action pressed, Color? accent = null)
    {
        ArgumentNullException.ThrowIfNull(pressed);
        Button button = AstralUiKit.CreateGhostButton(text, minHeight: 26.0f, fontSize: 10);
        AstralUiKit.ApplySegmentedState(button, active, accent ?? AstralPalette.AccentBrass);
        button.Pressed += pressed;
        return button;
    }

    public static Label CreateColumnLabel(string text, float minWidth, HorizontalAlignment align, Color color, int fontSize = 11)
    {
        var label = new Label
        {
            Text = text,
            CustomMinimumSize = new Vector2(minWidth, 0.0f),
            HorizontalAlignment = align,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(label, fontSize, color);
        return label;
    }

    private static MarginContainer AddMargins(Control panel, int padX, int padY)
    {
        var margin = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_left", padX);
        margin.AddThemeConstantOverride("margin_right", padX);
        margin.AddThemeConstantOverride("margin_top", padY);
        margin.AddThemeConstantOverride("margin_bottom", padY);
        panel.AddChild(margin);
        return margin;
    }
}
