using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Telemetry;

/// <summary>
/// Reusable stacked horizontal bar row for <see cref="RecountBoardView"/> that updates its controls in place so live
/// hover tooltips stay alive across frame refreshes during clashes.
/// </summary>
internal sealed class RecountBarRow
{
    private const float BarHeight = 6.0f;

    private readonly Label _badge;
    private readonly Label _name;
    private readonly Label _value;
    private readonly ColorRect _primary;
    private readonly ColorRect _secondary;
    private readonly ColorRect _empty;

    public RecountBarRow(VBoxContainer parent)
    {
        Root = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Stop };
        Root.AddThemeConstantOverride("separation", 3);
        parent.AddChild(Root);

        var header = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        header.AddThemeConstantOverride("separation", 6);
        Root.AddChild(header);

        _badge = new Label { Visible = false, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(_badge, 9, AstralPalette.TierApexGold, bold: true);
        header.AddChild(_badge);

        _name = new Label
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            ClipText = true,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_name, 10, AstralPalette.TextPrimary, bold: true);
        header.AddChild(_name);

        _value = new Label { MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(_value, 10, AstralPalette.TextSecondary, bold: true);
        header.AddChild(_value);

        (_primary, _secondary, _empty) = BuildBarTrack(Root);
    }

    public VBoxContainer Root { get; }

    /// <summary>Updates the row's text, tooltip, and bar segment shares in place without destroying the hovered node.</summary>
    public void Update(RecountRowModel model, Color primaryColor, Color secondaryColor)
    {
        if (Root.TooltipText != model.DetailTooltip)
        {
            Root.TooltipText = model.DetailTooltip;
        }

        _badge.Visible = model.AwardBadge is not null;
        if (model.AwardBadge is not null)
        {
            _badge.Text = RecountText.AwardBadgeBracketed(model.AwardBadge);
        }

        _name.Text = model.UnitName;
        _value.Text = model.ValueCaption;

        float primary = model.PrimaryShare;
        float secondary = model.SecondaryShare;
        float empty = 1.0f - primary - secondary;

        UpdateSegment(_primary, primary, primaryColor);
        UpdateSegment(_secondary, secondary, secondaryColor);
        UpdateSegment(_empty, empty, Colors.Transparent);
    }

    private static (ColorRect Primary, ColorRect Secondary, ColorRect Empty) BuildBarTrack(VBoxContainer box)
    {
        var track = new ColorRect
        {
            Color = AstralPalette.SurfaceInset,
            CustomMinimumSize = new Vector2(0.0f, BarHeight),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        box.AddChild(track);

        var fillRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        fillRow.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        fillRow.AddThemeConstantOverride("separation", 0);
        track.AddChild(fillRow);

        return (AddSegment(fillRow), AddSegment(fillRow), AddSegment(fillRow));
    }

    private static ColorRect AddSegment(HBoxContainer row)
    {
        var seg = new ColorRect
        {
            Visible = false,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        row.AddChild(seg);
        return seg;
    }

    private static void UpdateSegment(ColorRect segment, float ratio, Color color)
    {
        bool show = ratio > 0.001f;
        segment.Visible = show;
        if (show)
        {
            segment.Color = color;
            segment.SizeFlagsStretchRatio = ratio;
        }
    }
}
